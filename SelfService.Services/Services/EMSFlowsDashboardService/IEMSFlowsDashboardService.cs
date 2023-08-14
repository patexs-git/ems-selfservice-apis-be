using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSFlowsDashboardService
{
    public interface IEMSFlowsDashboardService
    {
        Task<ServiceOutput> GetRequestsBasedStatus(FlowsDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedGrade(FlowsDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedJobTitle(FlowsDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedSector(FlowsDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedYear(FlowsBasedYearRequest request);
        Task<ServiceOutput> GetRequestsBasedLocation(FlowsDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedFinanicalImapact(FlowsDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedSourceDestination(FlowsDashboardRequest request);
        Task<ServiceOutput> GetDropDownYears(Guid ProcessType);
    }
}
