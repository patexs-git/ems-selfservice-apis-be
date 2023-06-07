using Microsoft.EntityFrameworkCore;
using SelfService.DAL.DataContext;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.AdminDashboard;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Youxel.EntityFramework;
using AdminDashboardRequestList = SelfService.Entities.Entities.AdminDashboardRequestList;

namespace SelfService.DAL.Repository
{
    public class AdminDashboardRequestRepository : Repository<AdminDashboardRequestList>, IAdminDashboardRequestRepository
    {
        private SelfServiceDbContext _context;
        private DbContext _dbContext;
        public AdminDashboardRequestRepository(SelfServiceDbContext context, DbContext dbContext) : base(dbContext)
        {
            _context = context;
            _dbContext = dbContext;
        }

        public async Task<(int, List<AdminDashboardRequestList>)> GetAllPagedAsync(AdminDashboardRequestPaginationFilterDto filter)
        {
            var query = GetAdminDashboardRequestData(filter);
            return (query.Count(), await query.Skip(filter.Skip).Take(filter.Take).ToListAsync());
        }
        public async Task<List<AdminDashboardRequestList>> GetAllAsyncWithFilter(AdminDashboardRequestFilterDto filter)
        {
            var query = GetAdminDashboardRequestData(filter);
            return await query.ToListAsync();
        }
        public async Task<(int, List<AdminDashboardRequestList>)> GetAllPagedAsyncForGovernor(AdminDashboardGovernorRequestPaginationFilterDto filter)
        {
            var query = GetAdminDashboardGovernorRequestData(filter);
            return (query.Count(), await query.Skip(filter.Skip).Take(filter.Take).ToListAsync());
        }
        public async Task<List<AdminDashboardRequestList>> GetAllAsyncWithFilterForGovernor(AdminDashboardGovernorRequestFilterDto filter)
        {
            var query = GetAdminDashboardGovernorRequestData(filter);
            return await query.ToListAsync();
        }
        public async new Task<List<AdminDashboardRequestList>> GetAllAsync()
        {
            var query = _context.AdminDashboardRequest.AsQueryable().AsNoTracking();
            query = query.Include(r => r.Request).ThenInclude(s => s.Status)
                    .Include(r => r.Request).ThenInclude(el => el.RequestPendingOn);
            return await query.ToListAsync();
        }
        public async new Task<List<AdminDashboardRequestList>> GetAllAsyncForGovernor()
        {
            var query = _context.AdminDashboardRequest.AsQueryable().AsNoTracking();
            //query = query.Include(r => r.Request).ThenInclude(s => s.Status)
            //        .Include(r => r.Request).ThenInclude(el => el.RequestPendingOn);
            //query = query.Where(r => r.Request.RequestPendingOn.PendingOnCode == PendingOn.Governor);
            return await query.ToListAsync();
        }
        public async System.Threading.Tasks.Task UpdateRequestFromBPM(Request request)
        {
            if (request == null)
                return;

            var adminDashboardRequest = await _dbContext.Set<AdminDashboardRequestList>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (adminDashboardRequest == null)
                return;

            // Update Status & RequestPendingOn
            adminDashboardRequest.StatusId = request.StatusId;
            adminDashboardRequest.RequestPendingOnId = request.RequestPendingOnId;
            adminDashboardRequest.ModifiedDate = DateTime.Now;

            _dbContext.Set<AdminDashboardRequestList>().Update(adminDashboardRequest);
        }
        public async System.Threading.Tasks.Task UpdateRequestStatusFromBPM(Request request)
        {
            if (request == null)
                return;

            var adminDashboardRequest = await _dbContext.Set<AdminDashboardRequestList>().FirstOrDefaultAsync(c => c.RequestId == request.Id);
            if (adminDashboardRequest == null)
                return;

            adminDashboardRequest.StatusId = request.StatusId;
            adminDashboardRequest.ModifiedDate = DateTime.Now;

            _dbContext.Set<AdminDashboardRequestList>().Update(adminDashboardRequest);
        }
        #region Helper
        public IQueryable<AdminDashboardRequestList> GetAdminDashboardRequestData(AdminDashboardRequestPaginationFilterDto filter)
        {
            var query = _context.AdminDashboardRequest.AsQueryable().AsNoTracking();
            query = query.Include(r => r.Request).ThenInclude(s => s.Status)
                    .Include(r => r.Request).ThenInclude(el => el.RequestPendingOn);
            if (filter == null)
                return query;

            if (!string.IsNullOrWhiteSpace(filter.RequestType))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType);

            if (!string.IsNullOrWhiteSpace(filter.RequestType) &&
                !string.IsNullOrWhiteSpace(filter.MedicalRiskStatusCode))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType &&
                    r.MedicalRiskStatusCode == filter.MedicalRiskStatusCode);

            if (filter.StartDate.HasValue)
                query = query.Where(r => r.CreatedDate >= filter.StartDate);

            if (filter.EndDate.HasValue)
                query = query.Where(r => r.CreatedDate <= filter.EndDate);

            if (filter.Requesters?.Count > 0)
                query = query.Where(r => filter.Requesters.Contains(r.Request.CreatedByNameAr)
                || filter.Requesters.Contains(r.Request.CreatedByNameEn) || filter.Requesters.Contains(r.Request.CreatedByEmail));

            if (!string.IsNullOrWhiteSpace(filter.RequestId))
                query = query.Where(r => r.Request.RequestOrder.Contains(filter.RequestId));

            if (filter.RequestStatus.HasValue)
            {
                if (filter.RequestStatus == (int)Domain.Enum.Status.Pending)
                    query = query.Where(r => r.Request.StatusId == (int)Status.InProgress);
                else
                    query = query.Where(r => r.Request.StatusId == filter.RequestStatus);
            }

            return query.OrderByDescending(r => r.CreatedDate);
        }
        public IQueryable<AdminDashboardRequestList> GetAdminDashboardRequestData(AdminDashboardRequestFilterDto filter)
        {
            var query = _context.AdminDashboardRequest.AsQueryable().AsNoTracking();
            query = query.Include(r => r.Request).ThenInclude(s => s.Status)
                    .Include(r => r.Request).ThenInclude(el => el.RequestPendingOn);
            if (filter == null)
                return query;

            if (!string.IsNullOrWhiteSpace(filter.RequestType))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType);

            if (!string.IsNullOrWhiteSpace(filter.RequestType) &&
                !string.IsNullOrWhiteSpace(filter.MedicalRiskStatusCode))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType &&
                    r.MedicalRiskStatusCode == filter.MedicalRiskStatusCode);

            if (filter.StartDate.HasValue)
                query = query.Where(r => r.CreatedDate >= filter.StartDate);

            if (filter.EndDate.HasValue)
                query = query.Where(r => r.CreatedDate <= filter.EndDate);

            if (filter.Requesters?.Count > 0)
                query = query.Where(r => filter.Requesters.Contains(r.Request.CreatedByNameAr)
                || filter.Requesters.Contains(r.Request.CreatedByNameEn) || filter.Requesters.Contains(r.Request.CreatedByEmail));

            if (!string.IsNullOrWhiteSpace(filter.RequestId))
                query = query.Where(r => r.Request.RequestOrder.Contains(filter.RequestId));

            if (filter.RequestStatus.HasValue)
            {
                if (filter.RequestStatus == (int)Domain.Enum.Status.Pending)
                    query = query.Where(r => r.Request.StatusId == (int)Status.InProgress);
                else
                    query = query.Where(r => r.Request.StatusId == filter.RequestStatus);
            }

            return query.OrderByDescending(r => r.CreatedDate);
        }
        public IQueryable<AdminDashboardRequestList> GetAdminDashboardGovernorRequestData(AdminDashboardGovernorRequestPaginationFilterDto filter)
        {
            var query = _context.AdminDashboardRequest.AsQueryable().AsNoTracking();
            query = query.Include(r => r.RequestPendingOn).Include(r => r.Request).ThenInclude(s => s.Status)
                    .Include(r => r.Request).ThenInclude(el => el.RequestPendingOn);
            if (filter == null)
                return query;

            if (!string.IsNullOrWhiteSpace(filter.RequestType))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType);

            if (!string.IsNullOrWhiteSpace(filter.RequestType) &&
                !string.IsNullOrWhiteSpace(filter.MedicalRiskStatusCode))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType &&
                    r.MedicalRiskStatusCode == filter.MedicalRiskStatusCode);

            if (filter.StartDate.HasValue)
                query = query.Where(r => r.CreatedDate >= filter.StartDate);

            if (filter.EndDate.HasValue)
                query = query.Where(r => r.CreatedDate <= filter.EndDate);

            if (filter.Requesters?.Count > 0)
                query = query.Where(r => filter.Requesters.Contains(r.Request.CreatedByNameAr)
                || filter.Requesters.Contains(r.Request.CreatedByNameEn) || filter.Requesters.Contains(r.Request.CreatedByEmail));

            if (!string.IsNullOrWhiteSpace(filter.RequestId))
                query = query.Where(r => r.Request.RequestOrder.Contains(filter.RequestId));

            if (filter.RequestStatus.HasValue)
            {
                if (filter.RequestStatus == (int)Domain.Enum.Status.Pending)
                    query = query.Where(r => r.Request.RequestPendingOn.PendingOnCode == PendingOn.Governor);
                else
                    query = query.Where(r => r.Request.StatusId == filter.RequestStatus);
            }

            return query.OrderByDescending(r => r.CreatedDate);
        }
        public IQueryable<AdminDashboardRequestList> GetAdminDashboardGovernorRequestData(AdminDashboardGovernorRequestFilterDto filter)
        {
            var query = _context.AdminDashboardRequest.AsQueryable().AsNoTracking();
            query = query.Include(r => r.Request).ThenInclude(s => s.Status)
                    .Include(r => r.Request).ThenInclude(el => el.RequestPendingOn)
                    .Include(r => r.Request).ThenInclude(t => t.Tasks).ThenInclude(el => el.RequestPendingOn)
                    .Include(r => r.Request).ThenInclude(t => t.Tasks).ThenInclude(el => el.TakenAction);
            if (filter == null)
                return query;

            if (!string.IsNullOrWhiteSpace(filter.RequestType))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType);

            if (!string.IsNullOrWhiteSpace(filter.RequestType) &&
                !string.IsNullOrWhiteSpace(filter.MedicalRiskStatusCode))
                query = query.Where(r => r.SpecialCaseTypeKey == filter.RequestType &&
                    r.MedicalRiskStatusCode == filter.MedicalRiskStatusCode);

            if (filter.StartDate.HasValue)
                query = query.Where(r => r.CreatedDate >= filter.StartDate);

            if (filter.EndDate.HasValue)
                query = query.Where(r => r.CreatedDate <= filter.EndDate);

            if (filter.Requesters?.Count > 0)
                query = query.Where(r => filter.Requesters.Contains(r.Request.CreatedByNameAr)
                || filter.Requesters.Contains(r.Request.CreatedByNameEn) || filter.Requesters.Contains(r.Request.CreatedByEmail));

            if (!string.IsNullOrWhiteSpace(filter.RequestId))
                query = query.Where(r => r.Request.RequestOrder.Contains(filter.RequestId));

            if (filter.RequestStatus.HasValue)
            {
                if (filter.RequestStatus == (int)Domain.Enum.Status.Pending)
                    query = query.Where(r => r.Request.RequestPendingOn.PendingOnCode == PendingOn.Governor);
                else
                    query = query.Where(r => r.Request.StatusId == filter.RequestStatus);
            }

            return query.OrderByDescending(r => r.CreatedDate);
        }
        #endregion
    }
}
