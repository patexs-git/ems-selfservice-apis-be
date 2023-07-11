using SelfService.Integration.Repositories.NotificationRepository.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using Youxel.Dtos.RequestAndResponse;
using Microsoft.Extensions.Configuration;
using SelfService.Integration.Repositories.NotificationRepository.Dto.EMSDTO;

namespace SelfService.Integration.Repositories.NotificationRepository
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _urls;
        private readonly IConfiguration _configuration;

        public NotificationRepository(IRestSharpContainer restSharpContainer, IConfiguration configuration, MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _urls = microServicesUrls;
            _configuration = configuration;

        }
        public async Task<object> SendSurveyMail(SendSurveyMailRequest request)
        {
            var url = _urls.SendSurveyEmail;
              var headers = new Dictionary<string,string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<object>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], request, headers);
            return result.Result.Data;
        }
        public async Task<object> SendEmailWithTemplate(SendDelegateMailRequest request)
        {
            var url = _urls.SendEmailWithTemplate;
            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<object>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], request, headers);
            return result.Result.Data;
        }
        public async Task<object> SendEmailTemplate(SendEmailTemplateDto sendEmail)
        {
            var url = _urls.SendEmailTemplate;
            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<object>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], sendEmail, headers);
            return result.Result.Data;
        }
        public async Task<object> SendNotificationInAppEmsService(NotificationInAppEmsServiceDto notificationInAppEmsServiceDto)
        {
            var url = _urls.NotificationInApp;
            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<object>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], notificationInAppEmsServiceDto, headers);
            return result.Result.Data;
        }

        public async Task<object> SendGenericEmailAsync(SendGenericEmailDto request)
        {
            var url = _urls.SendGenericEmail;
            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<GenericGlobalResponse<object>>(url, Method.POST, _configuration["BasicAuth:UserName"], _configuration["BasicAuth:Password"], request, headers);
            return result.Result.Data;
        }
    }
}
