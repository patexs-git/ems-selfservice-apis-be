using SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSTempAssignmentService
{
    public interface IEMSTempAssignmentDashboardService
    {
        Task<ServiceOutput> GetRequestsBasedYears(TempAssignmentBasedYearsRequest request);
        Task<ServiceOutput> GetRequestsBasedStatus(TempAssignmentDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedGrade(TempAssignmentDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedSector(TempAssignmentDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedLocation(TempAssignmentDashboardRequest request);
        Task<ServiceOutput> GetRequestsBasedJobTitle(TempAssignmentDashboardRequest request);
    }
}
