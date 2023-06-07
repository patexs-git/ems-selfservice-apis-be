using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.FlexeraRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using static System.Net.Mime.MediaTypeNames;

namespace SelfService.Integration.Repositories.FlexeraRepository
{
    public class FlexeraRepository: ServiceResponse,IFlexeraRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;
        public readonly string basicURL = "";
        public readonly string Username = "";
        public readonly string Password = "";

        public FlexeraRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration)
        {
            _restSharpContainer = restSharpContainer;
            _configuration = configuration;
            basicURL = _configuration["Flexera_EXTERNAL:BASE_URL"];
            Username = _configuration["Flexera_EXTERNAL:USERNAME"];
            Password = _configuration["Flexera_EXTERNAL:PASSWORD"];
        }
        public async Task<ServiceOutput> GetSoftwareName()
        {
            var url = basicURL + "/categories";
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET,null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetProductName(int softwareId)
        {
            var url = basicURL + "/categories/"+ softwareId + "/catalogs" ;
            var headers = new Dictionary<string, string>()
            {
                {"X-ZATCA-Client-Id",Username},
                {"X-ZATCA-Client-Secret",Password}
            };
            var result = await _restSharpContainer.SendBasicRequest<dynamic>(url, Method.GET, null, headers);
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetDesktopName(string name)
        {
            var url = basicURL + "/users/zatca/"+ name + "/machines" ;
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
