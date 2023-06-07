using System.Threading.Tasks;
using Youxel.AccessToken.Dtos;
using Youxel.AccessToken.Repository;

namespace Youxel.AccessToken.Service
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepository _tokenRepository;

        public TokenService(ITokenRepository tokenRepository)
        {
            _tokenRepository = tokenRepository;
        }

        public async Task<AccessTokenResponse> GetAccessTokenAsync()
        {
            var result = await _tokenRepository.GetAccessTokenAsync();
            return result;
        }
    }
}
