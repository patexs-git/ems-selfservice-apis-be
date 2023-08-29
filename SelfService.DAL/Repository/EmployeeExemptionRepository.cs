using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeeExemption;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;

namespace SelfService.DAL.Repository
{
    public class EmployeeExemptionRepository : Repository<EmployeeExemption>, IEmployeeExemptionRepository
    {
        private SelfServiceDbContext _selfServiceDbContext;
        private readonly Language _language;

        public EmployeeExemptionRepository(DbContext context, SelfServiceDbContext selfServiceDbContext) : base(context)
        {
            _selfServiceDbContext = selfServiceDbContext;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en" ? Language.En : Language.Ar;
        }

        public async Task<List<EmployeeExemption>> GetEmployeeExemptions()
        {
            var query = _selfServiceDbContext.EmployeeExemptions.AsQueryable().AsNoTracking();
            query = query.Where(e => e.ExemptionEndDate > DateTime.Now && !e.IsDeleted);
            return await query.ToListAsync();
        }

        public async Task<(int, List<EmployeeExemption>)> GetEmployeeExemptionsPaged(BaseParam<EmployeeExemptionFilter> filter)
        {
            var take = filter.PageSize;
            var skip = --filter.PageNumber * filter.PageSize;
            var query = _selfServiceDbContext.EmployeeExemptions.AsQueryable().AsNoTracking();
            query = query.Where(e => e.ExemptionEndDate > DateTime.Now && !e.IsDeleted);
            if (filter == null)
                return (query.Count(), await query.Take(take).Skip(skip).ToListAsync());

            if (filter.Filter.EmployeeIds != null && filter.Filter.EmployeeIds.Any())
            {
                query = query.Where(e => filter.Filter.EmployeeIds.Contains(e.EmployeeId));
            }
            if (filter.Filter.LocationIds != null && filter.Filter.LocationIds.Any())
            {
                query = query.Where(e => filter.Filter.LocationIds.Contains(e.LocationId));
            }
            if (filter.Filter.SectorIds != null && filter.Filter.SectorIds.Any())
            {
                query = query.Where(e => filter.Filter.SectorIds.Contains(e.SectorId));
            }
            if (filter.Filter.JobCodes != null && filter.Filter.JobCodes.Any())
            {
                query = query.Where(e => filter.Filter.JobCodes.Contains(e.JobCode));
            }
            if (!string.IsNullOrWhiteSpace(filter.Filter.SearchKeyword))
            {
                if (_language == Language.En)
                {
                    query = query.Where(e =>
                        e.EmployeeId.Contains(filter.Filter.SearchKeyword) ||
                        e.ExemptionEndDate.ToString("dd-MM-yyyy").Contains(filter.Filter.SearchKeyword) ||
                        e.EmployeeNameEn.Contains(filter.Filter.SearchKeyword) ||
                        e.LocationEn.Contains(filter.Filter.SearchKeyword) ||
                        e.SectionEn.Contains(filter.Filter.SearchKeyword));
                }
                else
                {
                    query = query.Where(e =>
                        e.EmployeeId.Contains(filter.Filter.SearchKeyword) ||
                        e.ExemptionEndDate.ToString("dd-MM-yyyy").Contains(filter.Filter.SearchKeyword) ||
                        e.EmployeeNameAr.Contains(filter.Filter.SearchKeyword) ||
                        e.LocationAr.Contains(filter.Filter.SearchKeyword) ||
                        e.SectionAr.Contains(filter.Filter.SearchKeyword));
                }
            }

            return (query.Count(), await query.Take(take).Skip(skip).ToListAsync());
        }
    }
}
