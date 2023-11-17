using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.Dto;
using SelfService.Domain.Enum;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.AuditService
{
    public interface IAuditReportService
    {
        Task<ServiceOutput> GetEventTypesAsync(AuditTable service, string Controller);
        Task<ServiceOutput> GetControllsAsync(AuditTable service);
        Task<ServiceOutput> GetActionsAsync(AuditTable service, string Controller);
        Task<ServiceOutput> SearchAsync(BaseParam<AuditFilter> filter);
        Task<ServiceOutput> View(AuditTable service, string eventId);
        Task<ServiceOutput> GetDashboardCountsAsync(AuditTable service);
        Task<ServiceOutput> GetDashboardTopEventTypesAsync(AuditTable service);
        Task<ServiceOutput> ExportAsync(BaseParam<AuditFilter> filter);

    }
}
