using Microsoft.EntityFrameworkCore.Storage;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Services.Services.EMSRotationSpecialDashboard;
using SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService
{
    public class EMSRotationSpecialDashboardService : ServiceResponse, IEMSRotationSpecialDashboardService
    {
        private readonly IEMSRepository _emsRepository;
        private readonly IEmployeeExemptionRepository _employeeExemptionRepository;
        private readonly IEMSRotationRequestRepository _emsRotationRequestRepository;
        public EMSRotationSpecialDashboardService(IEMSRepository emsRepository,
            IEMSRotationCandidateDestinationRepository emsRotationCandidateRepository,
            IEmployeeExemptionRepository employeeExemptionRepository,
            IEMSRotationRequestRepository emsRotationRequestRepository)
        {
            _emsRepository = emsRepository;
            _employeeExemptionRepository = employeeExemptionRepository;
            _emsRotationRequestRepository = emsRotationRequestRepository;   
        }

        public async Task<ServiceOutput> GetEMSRotationSpecialNoEmployeesDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null)
                GetResponse(null, "ERR_EMS_Internal_47", false);

            var result = response.numberofEmployees;
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialTotalsatisfactionScoreDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.satisficationScore == null)
                return GetResponse(null, null, false);

            var result = new SatisfactionScoreResponse()
            {
                NoSatisfactionEmployee = Math.Round(Decimal.Parse(response.satisficationScore.satisfied), 2),
                NoNotSatisfactionEmployee = Math.Round(Decimal.Parse(response.satisficationScore.notSatisied), 2),
                TotalNoOfEmployees = Math.Round(Decimal.Parse(response.numberofEmployees.noOfEmployees), 2)
            };
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialSatisfactionScorePerPortDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.satisficationScorePerPorts == null)
                return GetResponse(null, "ERR_EMS_Internal_47", false);
           
            var result = response.satisficationScorePerPorts
                .Select(x => new NotSatisfactionScorePerPortResponse()
                {
                    PortId = x.portId,
                    portNameAr = x.portNameAr,
                    portNameEn = x.portNameEn,  
                    NoSatisfactionScore = x.satisfied,
                    NoNotSatisfactionScore = x.notSatisfied,
                    TotalNoOfEmployeePerPort = x.noOfEmployees,
                });

            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialTop5PortPreferenceDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.topPreferredPorts == null)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var result = response.topPreferredPorts
                .Select(x => new Top5PortPerferenceResponse
                {
                    PortId = x.portId,
                    PortNameAr = x.portNameAr,
                    PortNameEn = x.portNameEn,
                    PortTotalNumOfEmployees = x.noOfEmployees,
                    NotSatisfied = x.notSatisfied,
                    Satisfied = x.notSatisfied,
                });

            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialEmployeeDistributionDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.satisficationScorePerPorts == null)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var result = response.satisficationScorePerPorts
                .Select(x => new EmployeeDistributionResponse
                {
                    PortId = x.portId,
                    portNameAr = x.portNameAr,
                    portNameEn = x.portNameEn,
                    NoOfEmployees = x.noOfEmployees
                });

            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetEMSRotationSpecialDemandAndSupplyDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.demandAndSupply == null)
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var result = response.demandAndSupply
                .Select(x => new EmployeesDemandSupplyResponse
                {
                    PortId = x.portId,
                    portNameEn = x.portNameEn,
                    portNameAr = x.portNameAr,
                    demand = x.demand,
                    supply = x.supply
                });

            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetEMSRotationSpecialEmployeesRotatedExemptedDashboard()
        {
            var EmployeesRotated = await _emsRotationRequestRepository.FindAllAsync(x => x.IsGovernorApprove == true);
            var EmployeesExempted = await _employeeExemptionRepository.GetEmployeeExemptions();

            if (!EmployeesExempted.Any() && !EmployeesExempted.Any())
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            var response = new EmployeesRotatedExemptedResponse
            {
                TotalNoOfEmployees = EmployeesExempted.Count() + EmployeesRotated.Count(),
                NoOfRotationEmployees = EmployeesRotated.Count(),
                NoOfExemptedEmployees = EmployeesExempted.Count()
            };

            return GetResponse(response);
        }
    }
}
