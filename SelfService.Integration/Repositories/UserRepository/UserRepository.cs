using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.ADUserInfo;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly string _Client_Id;
        private readonly string _Client_Secret;

        public UserRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration, MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _microServicesUrls = microServicesUrls;
            _configuration = configuration;
            _Client_Id = _configuration["GAZTIBMHeaders:X-IBM-Client-Id"];
            _Client_Secret = _configuration["GAZTIBMHeaders:X-IBM-Client-Secret"];
        }

        public async Task<EmployeeInfoDto> UserInfo(string username, string domain, Language lang)
        {
            var url = _microServicesUrls.GetUserProfileByUsername + $"/{username}?domain={domain}";

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",lang.ToString()},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendBasicRequest<GenericGlobalResponse<EmployeeInfoDto>>(url, Method.GET, null, headers); 
            

            return result?.Result?.Data;
        }

        public async Task<IEnumerable<UserProfileInfoADDto>> GetUsersByIds(IEnumerable<string> employeeIds, Language language = Language.En)
        {
            var url = _microServicesUrls.GetUsersByIds;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode", language.ToString()},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<IEnumerable<UserProfileInfoADDto>>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], new EmployeeIds { Ids = employeeIds }, headers: headers);
          
            return result.Result.Data;
        }

        public async Task<IEnumerable<EmployeeInfoDto>> GetEmployeesByEmails(List<string> emails, Language language)
        {
            var url =  _microServicesUrls.GetEmployeesByEmails;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode", language.ToString()},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<IEnumerable<EmployeeInfoDto>>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], emails, headers: headers);

            return result.Result.Data;
        }
        public async Task<List<DynamicRole>> GetEmployeesByLevel(int level)
        {
            var url = _microServicesUrls.GetEmployeesByLevel+level;

            var headers = new Dictionary<string, string>()
            {
                {"X-IBM-Client-Id", _Client_Id},
                {"X-IBM-Client-Secret",_Client_Secret},
                {"Request-ID",null}
            };

            var result = await _restSharpContainer.SendRequest<LevelEmployeesDto>(url, Method.GET, null, headers: headers);

            return result?.data?.dynamicRoles;
        }
        public async Task<bool> VisibilityValid(string url,string userMail)
        {
            var fullUrl = _microServicesUrls._userManagerUrl + url+ "?userMail=" + userMail;

            var headers = new Dictionary<string, string>()
            {
                {"X-IBM-Client-Id", _Client_Id},
                {"X-IBM-Client-Secret",_Client_Secret},
                {"Request-ID",null}
            };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<bool>>(fullUrl, Method.GET, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], null, headers);
            if (result!=null && result.Success == true && result.Result?.Data!=null)
                return result.Result.Data;
            else
                return false;
        }
        public async Task<EmployeeNLevelDto> GetNLevelsDetails(string usermail)
        {
            var url = _configuration["ExternalServicesBaseUrls:Bpm"] + _configuration["ExternalServicesEndPoints:Bpm:GetNLevelDetails"];

            var headers = new Dictionary<string, string>()
            {
                {"Content-Type", "application/json"}
            };
            var payload = new { employeeEmailID = usermail };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EmployeeNLevelDto>(url, Method.POST, _configuration["BpmCredentials:UserName"], _configuration["BpmCredentials:Password"], payload, headers: headers);

            return result;
        }

        public async Task<EmployeeInfoDto> ProfileDetails(string username, Language lang)
        {
            var url = _microServicesUrls.GetUserProfileDetails + $"/{username}?domain={ "gazt"}";

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",lang.ToString()},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendBasicRequest<GenericGlobalResponse<EmployeeInfoDto>>(url, Method.GET, null, headers);

            return result?.Result?.Data;
        }

    }
}
