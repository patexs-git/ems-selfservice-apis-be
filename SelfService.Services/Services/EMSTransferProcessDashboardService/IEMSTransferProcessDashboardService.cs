using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSTransferProcessDashboardService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSTransferProcessDashboardService
{
    public interface IEMSTransferProcessDashboardService 
    {
        Task<ServiceOutput> GetRequestsBasedYears(TransferProcessBasedYearsRequest request);
        Task<ServiceOutput> GetRequestsBasedStatus(TransferProcessDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedGrade(TransferProcessDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedSector(TransferProcessDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedPort(TransferProcessDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedJobTitle(TransferProcessDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedFinanicalImpact(TransferProcessDashboardRequest request);
    }
}
