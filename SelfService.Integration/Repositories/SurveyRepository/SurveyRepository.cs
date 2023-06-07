using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.SurveyRepository.Dto;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.SurveyRepository
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly ILogger<SurveyRepository> _logger;
        private readonly string _Client_Id;
        private readonly string _Client_Secret;

        public SurveyRepository(ILogger<SurveyRepository> logger, IConfiguration configuration, IRestSharpContainer restSharpContainer, MicroServicesUrls microServicesUrls)
        {
            _logger = logger;
            _configuration = configuration;
            _restSharpContainer = restSharpContainer;
            _microServicesUrls = microServicesUrls;
            _Client_Id = _configuration["GAZTERPHeaders:X-IBM-Client-Id"];
            _Client_Secret = _configuration["GAZTERPHeaders:X-IBM-Client-Secret"];
        }
        public async Task<SurveyResponseDto> SubmitSurvey(SurveyRequestDto dto)
        {
            var url = _microServicesUrls.SubmitSurvey;

            var headers = new Dictionary<string, string>()
            {
                {"X-IBM-Client-Id", _Client_Id},
                {"X-IBM-Client-Secret",_Client_Secret},
                {"Request-ID",null}
            };

            //_logger.LogInformation("Survey-Info: Survey Payload" + JsonConvert.SerializeObject(dto) +" URL : " +url);


            var result = await _restSharpContainer.SendBasicRequestWithoutCredentials<SurveyResponseDto>(url, Method.POST, dto, headers: headers);

            //_logger.LogInformation("Survey-Info: Survey Response Payload" + JsonConvert.SerializeObject(result));

            return result;
        }
    }
}
