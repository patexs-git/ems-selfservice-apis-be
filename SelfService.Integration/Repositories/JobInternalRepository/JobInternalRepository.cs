using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Integration.Repositories.JobInternalRepository.DTOS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;

namespace SelfService.Integration.Repositories.JobInternalRepository
{
    public class JobInternalRepository : IJobInternalRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ExternalServicesUrls _externalServicesUrls;
        private readonly string _language;
        private readonly ILogger<JobInternalRepository> _logger;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly string _baseUrl;
        private readonly string _userName;
        private readonly string _password;
        public JobInternalRepository(ExternalServicesUrls externalServicesUrls,
            ILogger<JobInternalRepository> logger, IConfiguration configuration, IRestSharpContainer restSharpContainer)
        {
            _externalServicesUrls = externalServicesUrls;
            _logger = logger;
            _configuration = configuration;
            _restSharpContainer = restSharpContainer;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            _baseUrl = _configuration["ExternalServicesBaseUrls:EMS"];
            _userName = _configuration["BpmEMSCredentials:UserName"];
            _password = _configuration["BpmEMSCredentials:Password"];
        }
        public async Task<List<JobVacancyResponse>> GetJobVacancies()
        {
            //var url = string.Concat(_baseUrl, "ERPLookup/Section/", id);
            //var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<SectionInfoResponse>>(url, Method.GET, _userName, _password);

            var result = new EMSResponse<List<JobVacancyResponse>>();
            if (result?.Errors != null)
            {
                // LogErrors(result?.Errors);
                return null;
            }

            return result.Response;
        }
    }
}
