using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.DTO.Leaves;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BitrixIntegrationRepository;
using SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using static System.Net.Mime.MediaTypeNames;

namespace SelfService.Integration.Repositories.BitrixIntegrationRepository
{
    public class BitrixIntegrationRepository : ServiceResponse, IBitrixIntegrationRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IRestSharpContainer _restSharp;

        public BitrixIntegrationRepository(IConfiguration configuration, IRestSharpContainer restSharp)
        {
            _configuration = configuration;
            _restSharp = restSharp;

        }
        public async Task<GetTasksListResponse> GetTasksList(string userEmail, string Language, string start, string limit, string keyword)
        {
            var url = _configuration["BitrixIntegration:BaseURL"] + _configuration["BitrixIntegration:GetTasksList"]
            .Replace("{locale}", Language).Replace("{identifier}", userEmail).Replace("{start}", start).Replace("{limit}", limit).Replace("{keyword}", keyword);
            var headers = new Dictionary<string, string>()
            {
                {"Content-Type", "application/json"}
            };
            var Data = await _restSharp.SendBasicRequestWithCredentials<GetTasksListResponse>(url, Method.GET,
                _configuration["BitrixCredentials:UserName"], _configuration["BitrixCredentials:Password"], null, headers: headers);

            return Data;
        }

        public async Task<GetTaskDetailsResponse> GetTaskDetails(string taskId, string Language)
        {
            var url = _configuration["BitrixIntegration:BaseURL"] + _configuration["BitrixIntegration:GetTaskDetails"]
            .Replace("{locale}", Language).Replace("{identifier}", taskId);
            var headers = new Dictionary<string, string>()
            {
                {"Content-Type", "application/json"}
            };
            var Data = await _restSharp.SendBasicRequestWithCredentials<GetTaskDetailsResponse>(url, Method.GET,
                _configuration["BitrixCredentials:UserName"], _configuration["BitrixCredentials:Password"], null, headers: headers);

            return Data;
        }
    }
}
