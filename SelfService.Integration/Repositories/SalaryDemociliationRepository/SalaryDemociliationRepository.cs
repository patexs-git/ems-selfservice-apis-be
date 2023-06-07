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

namespace SelfService.Integration.Repositories.SalaryDemociliationRepository
{
    public class SalaryDemociliationRepository: ServiceResponse,ISalaryDemociliationRepository
    {
        private readonly IConfiguration _configuration; 
        private readonly IRestSharpContainer _restSharp;

        public SalaryDemociliationRepository( IConfiguration configuration, IRestSharpContainer restSharp)
        {
            _configuration = configuration; 
            _restSharp = restSharp;

        }
        public async Task<GetBankAccountListDto> getBankAccountList()
        { 

            var headers = new Dictionary<string, string>()
            {
                {"Content-Type", "application/json"}
            };
            var url = _configuration["ExternalServicesBaseUrls:Bpm"] + _configuration["ExternalServicesEndPoints:Bpm:GetBankList"];
            var result = await _restSharp.SendBasicRequest<GetBankAccountListDto>(
                    url, Method.GET, null); ;

            //var result = await _restSharp.SendBasicRequestWithCredentials<GetBankAccountListDto>(url, Method.GET, _configuration["Salary_Demociliation:UserName"], _configuration["Salary_Demociliation:Password"], null, headers: headers);

            return result;
        }
        #region Private Methods
        private Dictionary<string, string> GetIBMHeaders()
        {
            return new Dictionary<string, string>()
            {
                //{_configuration["GAZTERPHeaders:X-ZATCA-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]},
                //{_configuration["GAZTERPHeaders:X-ZATCA-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]},
                 {"Content-Type","application/json"} 
            };

        }
        #endregion

    }
}
