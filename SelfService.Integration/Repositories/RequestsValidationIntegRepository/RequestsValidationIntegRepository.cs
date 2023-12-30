using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.RequestsValidationIntegRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.ADUserInfo;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.UserRepository
{
    public class RequestsValidationIntegRepository : IRequestsValidationIntegRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly string _Client_Id;
        private readonly string _Client_Secret;

        public RequestsValidationIntegRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration, MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _microServicesUrls = microServicesUrls;
            _configuration = configuration;
            _Client_Id = _configuration["GAZTIBMHeaders:X-IBM-Client-Id"];
            _Client_Secret = _configuration["GAZTIBMHeaders:X-IBM-Client-Secret"];
        }

     

        public async Task<IEnumerable<UserDepartmentInfo>> GetEmployeesUnderDepartmentCode(string departmentCode)
        {
            var url = _microServicesUrls.GetEmployeesUnderDepartmentCode+departmentCode;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode", "en"},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<UsersInDepartmentDto>>(url, Method.GET, headers : headers);

            return result?.Result?.Data?.Data;
        }

    }
}
