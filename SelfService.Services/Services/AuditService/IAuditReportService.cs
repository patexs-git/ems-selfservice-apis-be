using Microsoft.AspNetCore.Mvc;
using SelfService.Domain.Dto;
using SelfService.Domain.Enum;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.AuditService
{
    public interface IAuditReportService
    {
        Task<ServiceOutput> GetEventTypesAsync(AuditTabel tabel, string Controller);
        Task<ServiceOutput> GetControllsAsync(AuditTabel tabel);
        Task<ServiceOutput> GetActionsAsync(AuditTabel tabel,string Controller);
        Task<ServiceOutput> SearchAsync(BaseParam<AuditFilter> filter);
        Task<ServiceOutput> GetDashboardCountsAsync(AuditTabel tabel);
        Task<ServiceOutput> GetDashboardTopEventTypesAsync(AuditTabel tabel);
        Task<ServiceOutput> ExportAsync(BaseParam<AuditFilter> filter);

    }
}
