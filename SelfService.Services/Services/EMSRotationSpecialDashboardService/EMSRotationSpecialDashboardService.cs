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
        private readonly IEmsRotationCandidateRepository _emsRotationCandidateRepository;
        private readonly IEmployeeExemptionRepository _employeeExemptionRepository;
        public EMSRotationSpecialDashboardService(IEMSRepository emsRepository, IEmsRotationCandidateRepository emsRotationCandidateRepository, IEmployeeExemptionRepository employeeExemptionRepository)
        {
            _emsRepository = emsRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _employeeExemptionRepository = employeeExemptionRepository;
        }

        public async Task<ServiceOutput> GetEMSRotationSpecialNoEmployeesDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null)
                GetResponse(null, "ERR_EMS_Internal_47", false);

            var result = response.TotalNumberOfEmpolyees;
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialTotalsatisfactionScoreDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.TotalSatisfactionScore == null)
                return GetResponse(null, null, false);

            var result = new SatisfactionScoreResponse()
            {
                NoSatisfactionEmployee = Convert.ToDecimal(response.TotalSatisfactionScore),
                NoNotSatisfactionEmployee =  (decimal)100 - Convert.ToDecimal(response.TotalSatisfactionScore),
                TotalNoOfEmployees = Convert.ToDecimal(response.TotalNumberOfEmpolyees)
            };

            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialSatisfactionScorePerPortDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.TotalSatisfactionScorePerPort == null && response.TotalNumberOfEmployeesPerPort == null)
                return GetResponse(null, null, false);

            var TotalSatisfactionScorePerPort = response.TotalSatisfactionScorePerPort.GroupBy(x => x.PortId)
                .Select(x => new NotSatisfactionScorePerPortResponse()
                {
                    PortId = x.FirstOrDefault().PortId,
                    NoNotSatisfactionScore = x.FirstOrDefault().PortScore,
                });

            var TotalNumberOfEmployeePerPort = response.TotalNumberOfEmployeesPerPort.GroupBy(x => x.PortId)
                .Select(x => new NotSatisfactionScorePerPortResponse()
                {
                    PortId = x.FirstOrDefault().PortId,
                    TotalNoOfEmployeePerPort = x.FirstOrDefault().PortTotalNumOfEmployees,
                });

            var result = TotalSatisfactionScorePerPort.Concat(TotalNumberOfEmployeePerPort).GroupBy(x => x.PortId)
                .Select(x => new NotSatisfactionScorePerPortResponse()
            {
                PortId = x.Key,
                NoNotSatisfactionScore = x.FirstOrDefault(x => x.NoNotSatisfactionScore != null)?.NoNotSatisfactionScore,
                TotalNoOfEmployeePerPort = x.FirstOrDefault(x => x.TotalNoOfEmployeePerPort != null)?.TotalNoOfEmployeePerPort,
                NoSatisfactionScore = Convert.ToInt16(x.FirstOrDefault(x => x.TotalNoOfEmployeePerPort != null)?.TotalNoOfEmployeePerPort) - Convert.ToInt16(x.FirstOrDefault(x => x.NoNotSatisfactionScore != null)?.NoNotSatisfactionScore)
            });

            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialTop5PortPreferenceDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.TopPreferredPorts == null)
                return GetResponse(null, null, false);

            var result = response.TopPreferredPorts
                .Select(x => new Top5PortPerferenceResponse
                {
                    PortId = x.PortId,
                    PortTotalNumOfEmployees = x.PortTotalNumOfEmployees
                });

            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEMSRotationSpecialEmployeeDistributionDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.TotalNumberOfEmployeesPerPort == null)
                return GetResponse(null, null, false);

            var result = response.TotalNumberOfEmployeesPerPort
                .Select(x => new EmployeeDistributionResponse
                {
                    PortId = x.PortId,
                    NoOfEmployees = x.PortTotalNumOfEmployees
                });

            return GetResponse(result); 
        }

        public async Task<ServiceOutput> GetEMSRotationSpecialDemandAndSupplyDashboard()
        {
            var response = await _emsRepository.GetRotationSpecialDashboard();

            if (response == null && response.DemandandSupplyVariation == null)
                return GetResponse(null, null, false);

            var result = response.DemandandSupplyVariation
                .Select(x => new EmployeesDemandSupplyResponse
                {
                    PortId = x.PortId,
                    PortVariation = x.PortVariation
                });
            
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetEMSRotationSpecialEmployeesRotatedExemptedDashboard()
        {
            var Employees = await _emsRotationCandidateRepository.GetEmployeesRotatedExempted();

            var EmployeesExempted = await _employeeExemptionRepository.GetEmployeeExemptions();

            if (!Employees.Any())
                return GetResponse(null);

            var response = new EmployeesRotatedExemptedResponse
            {
                TotalNoOfEmployees = EmployeesExempted.Count(),
                NoOfRotationEmployees = Employees.Where(x => x.IsExempt == true).Count(),
                NoOfExemptedEmployees = EmployeesExempted.Count()
            };

            return GetResponse(response);
        }
    }
}
