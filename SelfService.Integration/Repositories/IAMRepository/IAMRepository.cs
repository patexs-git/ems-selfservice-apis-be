using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.IAMRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using static System.Net.Mime.MediaTypeNames;

namespace SelfService.Integration.Repositories.IAMRepository
{
    public class IAMRepository: ServiceResponse,IIAmRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;
        public readonly string basicURL = "";
        public readonly string Username = "";
        public readonly string Password = "";

        public IAMRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration)
        {
            _restSharpContainer = restSharpContainer;
            _configuration = configuration;
            basicURL = _configuration["IAM_EXTERNAL:BASE_URL"];
            Username = _configuration["IAM_EXTERNAL:X-ZATCA-Client-Id"];
            Password = _configuration["IAM_EXTERNAL:X-ZATCA-Client-Secret"];
        }
        public async Task<ServiceOutput> GetApplications()
        {
            var url = basicURL + "/applications";
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET,null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetApplicationsFilter(string applicationType)
        {
            var url = basicURL + "/applications/findByType?applicationType=" + applicationType;
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetRequestTypes(string appName, string? userName)
        {
            var url = basicURL + "/applications/" + appName+ "/request-types?userName="+ userName;
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetAttributes(string appName,string? requestType,string? userName)
        {
            var url = basicURL + "/applications/" + appName + "/attributes?sendAttributes=true&requestType=" + requestType + "&userName="+ userName;
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetNotIntgeratedAttributes(string appName)
        {
            var url = basicURL + "/applications/non-integrated/" + appName + "/attributes?sendAttributes=true";
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEntitlements(string appName, string UserType)
        {
            var url = basicURL + "/entitlements?applicationName=" + appName + "&type="+ UserType;
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetEntitlementsWithParent(string appName, string type, string parentId)
        {
            var url = basicURL + "/entitlements?applicationName=" + appName + "&type=" + type + "&parentId=" + parentId;
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
    }
}
