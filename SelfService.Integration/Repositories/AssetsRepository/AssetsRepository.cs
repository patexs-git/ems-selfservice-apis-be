using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Dto;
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

namespace SelfService.Integration.Repositories.AssetsRepository
{
    public class AssetsRepository: ServiceResponse,IAssetsRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly IConfiguration _configuration;
        public readonly string URL = "";
      
        public AssetsRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration)
        {
            _restSharpContainer = restSharpContainer;
            _configuration = configuration;
            URL = _configuration["GET_ASSETS_ENDPOINT:URL"];
        }
        public async Task<ServiceOutput> GetAssets(string userName)
        {
            var url = URL + userName;
            var result = await _restSharpContainer.SendBasicRequest<UserAssetsResponseDto>(url, Method.GET,null, GetTempZatcaHeaders());
            return GetResponse(result);
        }


        private Dictionary<string, string> GetZatcaHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-ZATCA-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-ZATCA-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }
        private Dictionary<string, string> GetTempZatcaHeaders()
        {
            return new Dictionary<string, string>()
            {
                {_configuration["GAZTERPHeaders:X-Leaves-Client-Id-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Id"]},
                {_configuration["GAZTERPHeaders:X-Leaves-Client-Secret-Header"], _configuration["GAZTERPHeaders:X-ZATCA-Client-Secret"]},
                { "Request-ID", Guid.NewGuid().ToString()}
            };

        }
    }
}
