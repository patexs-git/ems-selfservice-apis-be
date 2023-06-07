using System.Threading.Tasks;
using Youxel.AccessToken.Dtos;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;
using Youxel.ServiceCatalog;
using Microsoft.Extensions.Configuration;

namespace Youxel.AccessToken.Repository

{
    public class TokenRepository : ITokenRepository
    {
        private readonly IjusoorMiddlewareServiceUrls _url;
        private readonly IConfiguration _configuration;
        private readonly IExternalHttpClient _externalHttpClient;

        public TokenRepository(IConfiguration configuration, IjusoorMiddlewareServiceUrls url, IExternalHttpClient externalHttpClient)
        {
            _configuration = configuration;
            _url = url;
            _externalHttpClient = externalHttpClient;
        }


        public async Task<AccessTokenResponse> GetAccessTokenAsync()
        {
            var accessTokenUrl = _url.AccessToken;
            AccessTokenRequest accessToken = new AccessTokenRequest();
            var username = _configuration["AccessTokenCredentials:Username"];
            var password = _configuration["AccessTokenCredentials:Password"];
            var xGatewayApiKey = _configuration["AccessTokenCredentials:xGatewayAPIKey"];
            var response = await _externalHttpClient.Post<AccessTokenResponse, AccessTokenRequest>(accessTokenUrl, accessToken, xGatewayApiKey, username, password);
            return response;
        }

    }
}
