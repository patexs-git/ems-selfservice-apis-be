using Microsoft.Extensions.Configuration;
using RestSharp;
using SelfService.Domain.DTO.LOV;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto;
using SelfService.Integration.Repositories.FileRepository.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.EDSRepository
{
    public class EDSRepository : IEDSRepository
    {

        private readonly IRestSharpContainer _restSharpContainer;
        private readonly MicroServicesUrls _microServicesUrls;
        public EDSRepository(IRestSharpContainer restSharpContainer,
            MicroServicesUrls microServicesUrls)
        {
            _restSharpContainer = restSharpContainer;
            _microServicesUrls = microServicesUrls;

        }

        public async Task<List<ValueDto>> GetValuesByListCodeAsync(string code, string Language)
        {
            var url = $"{_microServicesUrls.GetValuesByListCode}/{code}";

            var headers = new Dictionary<string, string>()
            {
                {"Content-Type", "application/json"},
                {"LanguageCode",Language }
            };
            var Data = await _restSharpContainer.SendRequest<GenericGlobalResponse<List<ValueDto>>>(url, Method.GET,
              null, headers: headers);

            return Data.Result.Data;
        }
    }
}
