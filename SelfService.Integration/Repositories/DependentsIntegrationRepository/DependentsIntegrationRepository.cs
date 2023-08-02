using RestSharp;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SelfService.Integration.Repositories.DependentsIntegrationRepository.Dto;

namespace SelfService.Integration.Repositories.DependentsIntegrationRepository
{
    public class DependentsIntegrationRepository : IDependentsIntegrationRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IRestSharpContainer _restSharp;

        public DependentsIntegrationRepository(IConfiguration configuration, IRestSharpContainer restSharp)
        {
            _configuration = configuration;
            _restSharp = restSharp;

        }

        public async Task<GetDependentResponse> GetDependants(string employeeId)
        {
            var url = _configuration["Esb:BaseURL"] + _configuration["Esb:EmployeeServices:GetDependents"] + employeeId;

            var headers = new Dictionary<string, string>()
            {
                {"Content-Type", "application/json"}
            };
            var Data = await _restSharp.SendBasicRequestWithCredentials<GetDependentResponse>(url, Method.GET,
                _configuration["Esb:EmployeeServices:UserName"], _configuration["Esb:EmployeeServices:Password"], null, headers: headers);

            return Data;
        }
    }
}
