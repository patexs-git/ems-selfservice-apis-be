using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.DTO.Leaves;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.HousingRepository.Dto;
using SelfService.Integration.Repositories.SalaryDemociliationRepository.Dto;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using static System.Net.Mime.MediaTypeNames;

namespace SelfService.Integration.Repositories.HousingRepository
{
    public class HousingRepository: ServiceResponse,IHousingRepository
    {
        private readonly IConfiguration _configuration; 
        private readonly IRestSharpContainer _restSharp;

        public HousingRepository( IConfiguration configuration, IRestSharpContainer restSharp)
        {
            _configuration = configuration; 
            _restSharp = restSharp;

        }
        public async Task<GetEmployeePerformanceEvaluationInformationDto> GetEmployeePerformanceEvaluationInformation(  string employeeId)
        {
            //var url = _configuration["HousingUrls:EmployeePerformanceEvaluationInformation"].Replace("{employee}", employeeId);
            //var Data = await _restSharp.SendRequest<GetEmployeePerformanceEvaluationInformationDto>(url, Method.GET,
            //    null, headers: GetIBMHeaders());
             
            var url = _configuration["ExternalServicesBaseUrls:BpmForKPIs"] + _configuration["ExternalServicesEndPoints:Bpm:EmployeePerformanceEvaluationInformation"].Replace("{employee}", employeeId);
            var Data = await _restSharp.SendBasicRequest<GetEmployeePerformanceEvaluationInformationDto>(
                    url, Method.GET, null); ;
            return Data; 
        }
        public async Task<GetEmployeeDisciplinarySanctionsInformation> GetEmployeeDisciplinarySanctionsInformation(  string employeeId)
        {
            var url = _configuration["HousingUrls:EmployeeDisciplinarySanctionsInformation"].Replace("{employee}", employeeId);
            var Data = await _restSharp.SendRequest<GetEmployeeDisciplinarySanctionsInformation>(url, Method.GET,
                null, headers: GetSmallZatcaHeaders());
                return Data;
             
        }
        public async Task<GetEmployeeDisciplinarySanctionsInformation> GetBankAccountList(  string employeeId)
        {
            var url = _configuration["HousingUrls:EmployeeDisciplinarySanctionsInformation"].Replace("{employee}", employeeId);
            var Data = await _restSharp.SendRequest<GetEmployeeDisciplinarySanctionsInformation>(url, Method.GET,
                null, headers: GetSmallZatcaHeaders());
                return Data;
             
        }
        #region Private Methods
        private Dictionary<string, string> GetZATCAHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-ZATCA-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-ZATCA-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }

        private Dictionary<string, string> GetSmallZatcaHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-Fury-Client-Id-Header"], _configuration["GAZTERPHeaders:X-IBM-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-Fury-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-IBM-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }
        #endregion
    }
}
