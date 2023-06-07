using System.Threading.Tasks;
using Youxel.AccessToken.Dtos;

namespace Youxel.AccessToken.Service
{
    public interface ITokenService
    {
        Task<AccessTokenResponse> GetAccessTokenAsync();
    }
}
