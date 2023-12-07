using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Audit.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using SelfService.Domain.DTO.Attatchment;

namespace SelfService.Integration.Helpers.RestSharp
{
    public class RestSharpContainer : IRestSharpContainer
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly ILogger<RestSharpContainer> _logger;
        private readonly RestClient _client;
        public RestSharpContainer(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ILogger<RestSharpContainer> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _logger = logger;
            _client = new RestClient();
        }
        public async Task<T> SendRequest<T>(string url, Method method, object obj = null, string urlEncoded = null, Dictionary<string, string> headers = null)
        {
            _client.CookieContainer = new CookieContainer();
            var request = new RestRequest(url, method);
            _client.Timeout = -1;
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.AddHeader(header.Key, header.Value);
                }
            }
            if (method == Method.POST || method == Method.PUT || method == Method.PATCH)
            {
                if (urlEncoded != null)
                {
                    request.AddHeader("content-type", "application/x-www-form-urlencoded");
                    request.AddParameter("application/x-www-form-urlencoded", urlEncoded, ParameterType.RequestBody);
                }
                else
                {
                    SetJsonContent(request, obj);
                    request.AddJsonBody(obj);
                }
            }
            if (_httpContextAccessor.HttpContext != null)
            {
                var accessToken = await _httpContextAccessor?.HttpContext?.GetTokenAsync("access_token");
                if (accessToken != null) request.AddHeader("Authorization", "Bearer " + accessToken);
            }
            var timer = DateTime.Now;
            var response = await _client.ExecuteAsync<T>(request);
            var duration = DateTime.Now - timer;
            T data;
            try
            {
                await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = JsonConvert.DeserializeObject(response.Content), ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers, ResponseStatusCode = response.StatusCode });
                data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception e)
            {
                await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = e.Message, Headers = headers,  ResponseStatusCode = response.StatusCode, ControllerName = "RestCall", ActionName = method.ToString() } );
                data = default(T);
            }
            //_logger.LogInformation($"Rest-Sharp: Url  {url}, {method.ToString()} , {JsonConvert.SerializeObject(obj)},{JsonConvert.SerializeObject(data)}");

            return data == null ? response.Data : data;
        }

        public async Task<T> SendBasicRequest<T>(string url, Method method, object obj = null, Dictionary<string, string> headers = null, bool logResponse = false)
        {
            try
            {
                _client.CookieContainer = new CookieContainer();
                _client.Authenticator =
                    new HttpBasicAuthenticator(_configuration["BpmCredentials:UserName"], _configuration["BpmCredentials:Password"]);

                var request = new RestRequest(url, method);
                _client.Timeout = -1;
                _client.ClearHandlers();

                request.AddHeader("Accept", "application/json");
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        request.AddHeader(header.Key, header.Value);
                    }
                }

                if (method == Method.POST || method == Method.PUT)
                {
                    SetJsonContent(request, obj);
                }
                //_logger.LogInformation($"Rest-Sharp: URL {url}");
                var timer = DateTime.Now;
                var response = await _client.ExecuteAsync<T>(request);
                var duration = DateTime.Now - timer;
                T data;
                try
                {
                    await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = JsonConvert.DeserializeObject(response.Content), ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers, ResponseStatusCode = response.StatusCode });
                    data = JsonConvert.DeserializeObject<T>(response.Content);

                }
                catch (Exception e)
                {
                    data = default(T);
                    await AuditScope.LogAsync(url,  new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = e.Message, Headers = headers, ResponseStatusCode = response.StatusCode, ControllerName = "RestCall", ActionName = method.ToString()  });
                }
                return data == null ? response.Data : data;
            }
            catch (Exception e)
            {
                await AuditScope.LogAsync(url, new { Duration = 0,Request = obj, Response = e.Message, ControllerName = "RestCall", ActionName = method.ToString() , Headers = headers });
                throw;
            }

        }

        public async Task<T> SendBasicRequestWithCredentials<T>(string url, Method method, string username, string password, object obj = null, Dictionary<string, string> headers = null)
        {
            try
            {
                _client.CookieContainer = new CookieContainer();
                _client.Authenticator =
                    new HttpBasicAuthenticator(username, password);

                var request = new RestRequest(url, method);
                _client.Timeout = -1;
                _client.ClearHandlers();

                request.AddHeader("Accept", "application/json");
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        request.AddHeader(header.Key, header.Value);
                    }
                }

                if (method == Method.POST || method == Method.PUT)
                {
                    SetJsonContent(request, obj);
                }
                //_logger.LogInformation($"Rest-Sharp: URL {url}");
                var timer = DateTime.Now;
                var response = await _client.ExecuteAsync<T>(request);
                var duration = DateTime.Now - timer; T data;
                try
                {
                    await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = JsonConvert.DeserializeObject(response.Content), ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers, ResponseStatusCode = response.StatusCode });
                    data = JsonConvert.DeserializeObject<T>(response.Content);

                }
                catch (Exception e)
                {
                    data = default(T);
                    await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = e.Message, Headers = headers, ResponseStatusCode = response.StatusCode, ControllerName = "RestCall", ActionName = method.ToString() });
                }
                return data == null ? response.Data : data;
            }
            catch (Exception e)
            {
                await AuditScope.LogAsync(url, new { Duration = 0, Request = obj, Response = e.Message, ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers });
                throw;
            }
        }

        public async Task<T> SendBasicRequestWithoutCredentials<T>(string url, Method method, object obj = null, Dictionary<string, string> headers = null)
        {
            try
            {

                var request = new RestRequest(url, method);
                _client.Timeout = -1;
                _client.ClearHandlers();

                request.AddHeader("Accept", "application/json");
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        request.AddHeader(header.Key, header.Value);
                    }
                }

                if (method == Method.POST || method == Method.PUT)
                {
                    SetJsonContent(request, obj);
                }
                //_logger.LogInformation($"Rest-Sharp: URL {url}");
                var timer = DateTime.Now;
                var response = await _client.ExecuteAsync<T>(request);
                var duration = DateTime.Now - timer; T data;
                try
                {
                    await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = JsonConvert.DeserializeObject(response.Content), ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers, ResponseStatusCode = response.StatusCode });
                    data = JsonConvert.DeserializeObject<T>(response.Content);

                }
                catch (Exception e)
                {
                    data = default(T);
                    await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = e.Message, Headers = headers, ResponseStatusCode = response.StatusCode, ControllerName = "RestCall", ActionName = method.ToString() });
                }
                return data == null ? response.Data : data;
            }
            catch (Exception e)
            {
                await AuditScope.LogAsync(url, new { Duration = 0, Request = obj, Response = e.Message, ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers });
                throw;
            }

        }

        private void SetJsonContent(RestRequest request, object obj)
        {
            request.RequestFormat = DataFormat.Json;
            request.JsonSerializer = NewtonsoftJsonSerializer.Default;
            request.AddJsonBody(obj);
        }

        public async Task<UploadFileInFileManagerResponse> SendRequestAttachFileManagerEms(string url, Method method, string userName, string password, object obj = null, string urlEncoded = null, Dictionary<string, string> headers = null)
        {
            //_client.CookieContainer = new CookieContainer();
            var request = new RestRequest(url, method);
            _client.Authenticator =
                    new HttpBasicAuthenticator(userName, password);
            //_client.Timeout = -1;
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.AddHeader(header.Key, header.Value);
                }
            }

            if (_httpContextAccessor.HttpContext != null)
            {
                var accessToken = await _httpContextAccessor?.HttpContext?.GetTokenAsync("access_token");
                if (accessToken != null) request.AddHeader("Authorization", "Bearer " + accessToken);
            }
            var y = obj as List<IFormFile>;
            foreach (var item in y)
            {
                using (var ms = new MemoryStream())
                {
                    item.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    string s = Convert.ToBase64String(fileBytes);
                    // act on the Base64 data
                    request.AddFileBytes("files", fileBytes, item.FileName, item.ContentType);
                }
            }
            var timer = DateTime.Now;
            var response = await _client.ExecuteAsync(request) as IRestResponse;
            var duration = DateTime.Now - timer;
            await AuditScope.LogAsync(url, new { Duration = duration.TotalMilliseconds.ToString(), Request = obj, Response = JsonConvert.DeserializeObject(response.Content), ControllerName = "RestCall", ActionName = method.ToString(), Headers = headers, ResponseStatusCode = response.StatusCode });

            var data = JsonConvert.DeserializeObject<UploadFileInFileManagerResponse>(response.Content);

            return data;
        }


    }
}
