using System.Collections.Generic;
using System.Threading.Tasks;
using RestSharp;
using SelfService.Domain.DTO.Attatchment;

namespace SelfService.Integration.Helpers.RestSharp
{
    public interface IRestSharpContainer
    {
        Task<T> SendRequest<T>(string url, Method method, object obj = null, string urlEncoded = null,
            Dictionary<string, string> headers = null);

        Task<T> SendBasicRequest<T>(string url, Method method, object obj = null,
            Dictionary<string, string> headers = null,bool logResponse = false);

        Task<T> SendBasicRequestWithCredentials<T>(string url, Method method, string username, string password,
            object obj = null, Dictionary<string, string> headers = null);

        Task<T> SendBasicRequestWithoutCredentials<T>(string url, Method method, object obj = null,
            Dictionary<string, string> headers = null);
        Task<UploadFileInFileManagerResponse> SendRequestAttachFileManagerEms(string url, Method method, string userName, string password, object obj = null, string urlEncoded = null, Dictionary<string, string> headers = null);

    }
}