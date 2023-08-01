using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EMSTempAssignmentService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSTempAssignmentService
{
    public class EMSTempAssignmentDashboardService : ServiceOutput, IEMSTempAssignmentDashboardService
    {
        private readonly IEMSTempAssignmentRequestsDashboardsRepository _emsTempAssignRepository;
        public EMSTempAssignmentDashboardService(IEMSTempAssignmentRequestsDashboardsRepository emsTempAssignRepository)
        {
            _emsTempAssignRepository = emsTempAssignRepository;
        }
        public Task<ServiceOutput> GetRequestsBasedGrade(TempAssignmentDashboardRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceOutput> GetRequestsBasedJobTitle(TempAssignmentDashboardRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceOutput> GetRequestsBasedLocation(TempAssignmentDashboardRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceOutput> GetRequestsBasedSector(TempAssignmentDashboardRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceOutput> GetRequestsBasedStatus(TempAssignmentDashboardRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceOutput> GetRequestsBasedYears(TempAssignmentBasedYearsRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
