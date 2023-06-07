using System.Collections.Generic;
using System.Threading.Tasks;

namespace Youxel.Helpers.HttpClientHelper.ExternalHelper
{
    public interface IExternalHttpClient : IHttpClientHelper
    {
        Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string accessToken);
        Task<TOutput> PostWithHeaders<TOutput, TInput>(string url, TInput input, List<Dictionary<string, string>> Headers);
        Task<TOutput> GetWithHeaders<TOutput>(string url, List<Dictionary<string, string>> Headers);
        Task<TOutput> PostTestForProduction<TOutput, TInput>(string url, TInput input);
        Task<TOutput> PostWithoutToken<TOutput, TInput>(string url, TInput input, string xGatewayAPIKey, string username, string password);
    }
}
