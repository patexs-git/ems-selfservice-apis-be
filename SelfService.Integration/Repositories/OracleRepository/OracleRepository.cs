using Audit.Core;
using RestSharp;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.OracleRepository.Dtos.Response;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.OracleRepository
{
    public class OracleRepository : IOracleRepository
    {
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _microServicesUrls;

        public OracleRepository(IRestSharpContainer restSharpContainer, MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _microServicesUrls = microServicesUrls;
        }

        public async Task<bool> AddSpecialCircumstancesTransferRequest(AddSpecialCircumstancesTransferRequestDto dto)
        {

            var url = _microServicesUrls.AddSpecialCircumstancesTransferRequestUrl;

            var headers = new Dictionary<string, string>()
            {
                 {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                 {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.POST, dto, null, headers);

            return result?.Result?.Data != null;
        }


        public async Task<bool> AdminDashboardUpdateRequest(EditAdminDashboardRequestListOraDto dto)
        {
            var url = _microServicesUrls.AdminDashboardUpdateRequestUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.POST, dto, null, headers);

            return result?.Result?.Data != null;
        }

        public async Task<OracleCommonResponse> UpdateSpecialCircumstancesTransferRequest(UpdateSpecialCircumstancesTransferRequestDto dto)
        {
            var url = _microServicesUrls.UpdateSpecialCircumstancesTransferRequestUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<OracleCommonResponse>(url, Method.POST, dto, null, headers);

            return result;
        }

        public async Task<bool> UpdateSpecialCircumstancesTransferRequestStatus(UpdateSpecialCircumstancesTransferRequestStatusDto dto)
        {
            var url = _microServicesUrls.UpdateSpecialCircumstancesTransferRequestStatusUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.POST, dto, null, headers);

            return result?.Result?.Data != null;
        }

        public async Task<bool> UpdateMedicalRiskForSpecialCircumstancesTransferRequest(UpdateMedicalRiskForSpecialCircumstancesTransferRequestDto dto)
        {
            var url = _microServicesUrls.UpdateMedicalRiskForSpecialCircumstancesTransferRequestUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<GenericGlobalResponse<object>>(url, Method.POST, dto, null, headers);

            return result?.Result?.Data != null;
        }

        public async Task<OracleCommonResponse> ExecuteTaskAction(ExecuteTaskRequest dto)
        {
            var url = _microServicesUrls.AddTaskActionUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<OracleCommonResponse>(url, Method.POST, dto, null, headers);

            return result;
        }

        public async Task<bool> UpdateScoreForSpecialCircumstancesTransferRequest(UpdateScoreForSpecialCircumstancesTransferRequestDto dto)
        {
            var url = _microServicesUrls.UpdateSpecialCircumstancesTransferRequestScoreUrl;

            var headers = new Dictionary<string, string>()
            {
                {"languageCode",Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName},
                {"platForm","Web"}
            };

            var result = await _restSharpContainer.SendRequest<OracleCommonResponse>(url, Method.POST, dto, null, headers);

            return result?.Result?.Data != null;
        }
    }
}
