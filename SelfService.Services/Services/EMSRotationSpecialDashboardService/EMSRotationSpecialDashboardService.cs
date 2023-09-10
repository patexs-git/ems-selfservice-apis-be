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
        public EMSRotationSpecialDashboardService(IEMSRepository emsRepository)
        {
            _emsRepository = emsRepository;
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
                NoNotSatisfactionEmployee =  (decimal)100 - Convert.ToDecimal(response.TotalSatisfactionScore)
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

        //public async Task<ServiceOutput> GetEMSRotationSpecialDemandAndSupplyDashboard()
        //{
        //    var response = await _emsRepository.GetRotationSpecialDashboard();

        //    if (response == null && response.DemandandSupplyVariation == null)
        //        return GetResponse(null, null, false);

        //    var result = response.DemandandSupplyVariation
        //}
    }
}
