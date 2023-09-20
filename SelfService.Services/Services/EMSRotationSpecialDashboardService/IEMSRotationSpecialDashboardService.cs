using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSRotationSpecialDashboard
{
    public interface IEMSRotationSpecialDashboardService
    {
        Task<ServiceOutput> GetEMSRotationSpecialNoEmployeesDashboard();
        Task<ServiceOutput> GetEMSRotationSpecialTotalsatisfactionScoreDashboard();
        Task<ServiceOutput> GetEMSRotationSpecialSatisfactionScorePerPortDashboard();
        Task<ServiceOutput> GetEMSRotationSpecialTop5PortPreferenceDashboard();
        Task<ServiceOutput> GetEMSRotationSpecialEmployeeDistributionDashboard();
        Task<ServiceOutput> GetEMSRotationSpecialDemandAndSupplyDashboard();
        //Task<ServiceOutput> GetEMSRotationSpecialEmployeesRotatedExemptedDashboard();

    }
}
