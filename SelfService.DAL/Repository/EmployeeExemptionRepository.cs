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

        public async Task<(int, List<EmployeeExemption>)> GetEmployeeExemptionsPaged(EmployeeExemptionFilter filter)
        {
            var query = _selfServiceDbContext.EmployeeExemptions.AsQueryable().AsNoTracking();
            query = query.Where(e => e.ExemptionEndDate > DateTime.Now && !e.IsDeleted);
            if (filter == null)
                return (query.Count(), await query.Take(filter.Take).Skip(filter.Skip).ToListAsync());

            if (filter.EmployeeIds != null && filter.EmployeeIds.Any())
            {
                query = query.Where(e => filter.EmployeeIds.Contains(e.EmployeeId));
            }
            if (filter.LocationIds != null && filter.LocationIds.Any())
            {
                query = query.Where(e => filter.LocationIds.Contains(e.LocationId));
            }
            if (filter.SectorIds != null && filter.SectorIds.Any())
            {
                query = query.Where(e => filter.SectorIds.Contains(e.SectorId));
            }
            if (filter.JobCodes != null && filter.JobCodes.Any())
            {
                query = query.Where(e => filter.JobCodes.Contains(e.JobCode));
            }
            if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            {
                if (_language == Language.En)
                {
                    query = query.Where(e =>
                        e.EmployeeId.Contains(filter.SearchKeyword) ||
                        //e.ExemptionEndDate.ToString("dd-MM-yyyy").Contains(filter.SearchKeyword) ||
                        e.EmployeeNameEn.Contains(filter.SearchKeyword) ||
                        e.LocationEn.Contains(filter.SearchKeyword) ||
                        e.SectionEn.Contains(filter.SearchKeyword)||
                        e.SectorEn.Contains(filter.SearchKeyword)||
                        e.JobTitleEn.Contains(filter.SearchKeyword));
                }
                else
                {
                    query = query.Where(e =>
                        e.EmployeeId.Contains(filter.SearchKeyword) ||
                        //e.ExemptionEndDate.ToString("dd-MM-yyyy").Contains(filter.SearchKeyword) ||
                        e.EmployeeNameAr.Contains(filter.SearchKeyword) ||
                        e.LocationAr.Contains(filter.SearchKeyword) ||
                        e.SectionAr.Contains(filter.SearchKeyword)||
                        e.SectorEn.Contains(filter.SearchKeyword) ||
                        e.JobTitleEn.Contains(filter.SearchKeyword));
                }
            }

            return (query.Count(), await query.Take(filter.Take).Skip(filter.Skip).ToListAsync());
        }

        public async Task<List<EmployeeExemption>> GetAllEmployeeExemptions(ExportEmployeeExemptionsFilter filter)
        {
            var query = _selfServiceDbContext.EmployeeExemptions.AsQueryable().AsNoTracking();
            query = query.Where(e => e.ExemptionEndDate > DateTime.Now && !e.IsDeleted);
            if (filter == null)
                return await query.ToListAsync();

            if (filter.EmployeeIds != null && filter.EmployeeIds.Any())
            {
                query = query.Where(e => filter.EmployeeIds.Contains(e.EmployeeId));
            }
            if (filter.LocationIds != null && filter.LocationIds.Any())
            {
                query = query.Where(e => filter.LocationIds.Contains(e.LocationId));
            }
            if (filter.SectorIds != null && filter.SectorIds.Any())
            {
                query = query.Where(e => filter.SectorIds.Contains(e.SectorId));
            }
            if (filter.JobCodes != null && filter.JobCodes.Any())
            {
                query = query.Where(e => filter.JobCodes.Contains(e.JobCode));
            }
            if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            {
                if (_language == Language.En)
                {
                    query = query.Where(e =>
                        e.EmployeeId.Contains(filter.SearchKeyword) ||
                        //e.ExemptionEndDate.ToString("dd-MM-yyyy").Contains(filter.SearchKeyword) ||
                        e.EmployeeNameEn.Contains(filter.SearchKeyword) ||
                        e.LocationEn.Contains(filter.SearchKeyword) ||
                        e.SectionEn.Contains(filter.SearchKeyword));
                }
                else
                {
                    query = query.Where(e =>
                        e.EmployeeId.Contains(filter.SearchKeyword) ||
                        //e.ExemptionEndDate.ToString("dd-MM-yyyy").Contains(filter.SearchKeyword) ||
                        e.EmployeeNameAr.Contains(filter.SearchKeyword) ||
                        e.LocationAr.Contains(filter.SearchKeyword) ||
                        e.SectionAr.Contains(filter.SearchKeyword));
                }
            }

            return await query.ToListAsync();
        }
    }
}
