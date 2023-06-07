using Youxel.AccessToken.Repository;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Youxel.ServiceCatalog;
using System.Collections.Generic;
using Youxel.Dtos;

namespace Youxel.Repositories
{
    public class HttpClientRepository : IHttpClientRepository
    {
        private readonly IExternalHttpClient _externalHttpClient;
        private readonly ITokenRepository _tokenRepository;
        private readonly IConfiguration _configuration;
        private readonly IjusoorMiddlewareServiceUrls _url;

        public HttpClientRepository(IExternalHttpClient externalHttpClient, ITokenRepository tokenRepository, IConfiguration configuration, IjusoorMiddlewareServiceUrls url)
        {
            _externalHttpClient = externalHttpClient;
            _tokenRepository = tokenRepository;
            _configuration = configuration;
            _url = url;
        }


        public async Task<TDO> GetPersonBriefDetails<TDO>(string personId, string businessGroupId, string email, string language, string key)
        {
            var token = await _tokenRepository.GetAccessTokenAsync();
            string url = $"{_url.GetPersonTransportationAllowance}?personId={personId}&businessGroupId={businessGroupId}&email={email}&language={language}&key={key}";

            return await _externalHttpClient.GetWithJWTToken<TDO>(url, token.jwt);
        }

        public async Task<TRes> UpdateAssetAssignment<TRes, TReq>(TReq assignAssetRequestDto)
        {
            var token = await _tokenRepository.GetAccessTokenAsync();
            var result = await _externalHttpClient.Post<TRes, TReq>(_url.UpdateAssetAssignment, assignAssetRequestDto, token.jwt);
            return result;
        }

    }
}
