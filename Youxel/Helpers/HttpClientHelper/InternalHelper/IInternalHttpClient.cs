
using Youxel.Dtos;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Youxel.Helpers.HttpClientHelper.InternalHelper
{
    public interface IInternalHttpClient : IHttpClientHelper
    {
        Task<TOutput> PostFile<TOutput>(string url, Byte[] input, string mediatype);
        Task PostWithBasicAuth<TOutput, TInput>(string url, TInput input, string username, string password);
        Task<byte[]> GetAsByteArray<TOutput>(string url);
        Task<TOutput> ReturnPostWithBasicAuth<TOutput, TInput>(string url, TInput input, string userName,
            string password, Language languageCode);
        Task<TOutput> GetWithBasicAuth<TOutput>(string url, string userName,string password);
        Task<TOutput> PostFiles<TOutput>(IFormFileCollection files, string url);
    }
}
