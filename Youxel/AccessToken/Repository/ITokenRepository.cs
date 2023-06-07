using System.Threading.Tasks;
using Youxel.AccessToken.Dtos;

namespace Youxel.AccessToken.Repository
{
    public interface ITokenRepository
    {
        Task<AccessTokenResponse> GetAccessTokenAsync();
    }
}
