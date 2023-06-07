using System.Threading.Tasks;
using Youxel.Dtos;

namespace Youxel.Helpers.HttpClientHelper
{
    public interface IHttpClientHelper
    {
        Task<TOutput> Get<TOutput>(string url, Language languageCode/*,*/ /*params string[] parameters*/);
        Task<TOutput> Get<TOutput>(string url);
        Task<TOutput> GetWithJWTToken<TOutput>(string url, string token);


        Task<TOutput> Post<TOutput, TInput>(string url, TInput input, bool prodConfig = false);
        Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string accessToken);
        Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string username, string password);
        Task<TOutput> Post<TOutput, TInput>(string url, TInput input, Language languageCode);

    }
}