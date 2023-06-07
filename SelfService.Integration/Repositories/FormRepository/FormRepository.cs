using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.FormRepository
{
    public class FormRepository : IFormRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _urls;

        public FormRepository(IRestSharpContainer restSharpContainer, MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _urls = microServicesUrls;
        }

        public async Task<object> GetForm(string formCode, int? version = null)
        {
            var url = _urls.GetFormUrl + $"?formCode={formCode}&version={version}";

            var headers = new Dictionary<string,string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.GET,null , null,headers);

            return result.Result.Data;
        }

        public async Task<object> GetEditForm(ViewFormRequest request)
        {
            var url = _urls.GetEditFormUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.POST, request, null, headers);

            return result.Result.Data;
        }

        public async Task<object> GetViewForm(ViewFormRequest request)
        {
            var url = _urls.GetViewFormUrl;
            
            var headers = new Dictionary<string,string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.POST,request , null,headers);

            return result?.Result?.Data;
        }
    }
}
