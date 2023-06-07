using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Youxel.Helpers.HttpClientHelper.InternalHelper
{
    public class InternalHttpClient : IInternalHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<InternalHttpClient> _logger;

        public InternalHttpClient(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, ILogger<InternalHttpClient> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            AddTokenToHeader();
        }


        public async Task<TOutput> GetWithJWTToken<TOutput>(string url, string token)
        {


            try
            {
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/*+xml;version=5.1");
                var httpResponseMessage = await _httpClient.GetAsync(url);
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ERROR_GetWithJWTToken: ------{exceptionJson}---------------");

                throw;
            }
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string userName, string password)
        {
            try
            {

                _httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", xGatewayApiKey);
                var httpResponseMessage = await _httpClient.PostAsync(url, GetStringContent(input));
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {

                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException,
                //    url
                //};
                SharedMethods.SetUserIdLogError(userName);
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ERROR: ------{exceptionJson}---------------");
                throw;

            }
        }

        public async Task PostWithBasicAuth<TOutput, TInput>(string url, TInput input, string userName, string password)
        {

            try
            {

                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic",
                        GetBase64StringOfUserNameAndPassword(userName, password));
                _httpClient.DefaultRequestHeaders.Add("LanguageCode", "En");
                var inputSerilized = JsonConvert.SerializeObject(input);

                var stringContent = new StringContent(inputSerilized, Encoding.UTF8, "application/json");

                var httpResponseMessage = await _httpClient.PostAsync(url, stringContent);
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();

                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
            }
            catch (Exception e)
            {
                SharedMethods.SetUserIdLogError(userName);
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------PostWithBasicAuth:ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }

        public async Task<TOutput> GetWithBasicAuth<TOutput>(string url, string userName, string password)
        {
            try
            {
                //var lang = languageCode == Language.Ar ? "Ar" : "En";
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(userName, password));

                //_httpClient.DefaultRequestHeaders.Remove("LanguageCode");

                //_httpClient.DefaultRequestHeaders.Add("LanguageCode", lang);

                var httpResponseMessage = await _httpClient.GetAsync(url);

                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();

                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //SharedMethods.SetUserIdLogError(userName);
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);
                //_logger.LogError($"--------Exception at post with basic auth internally-------");
                //_logger.LogError($"----------{exceptionJson}---------------");

                SharedMethods.SetUserIdLogError(userName);
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> ReturnPostWithBasicAuth<TOutput, TInput>(string url, TInput input, string userName, string password, Language languageCode)
        {
            try
            {
                var lang = languageCode == Language.Ar ? "Ar" : "En";
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(userName, password));

                _httpClient.DefaultRequestHeaders.Remove("LanguageCode");

                _httpClient.DefaultRequestHeaders.Add("LanguageCode", lang);

                var httpResponseMessage = await _httpClient.PostAsync(url, GetStringContent(input));

                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();

                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //SharedMethods.SetUserIdLogError(userName);
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);
                //_logger.LogError($"--------Exception at post with basic auth internally-------");
                //_logger.LogError($"----------{exceptionJson}---------------");

                SharedMethods.SetUserIdLogError(userName);
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string accessToken)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("bearer", accessToken);
                _httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", xGatewayApiKey);
                throw new NotImplementedException();
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------Post:ERROR : ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> Get<TOutput>(string url, Language languageCode)
        {
            try
            {
                var lang = languageCode == Language.Ar ? "AR" : "EN";
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/*+xml;version=5.1");
                _httpClient.DefaultRequestHeaders.Add("LanguageCode", lang);

                var httpResponseMessage = await _httpClient.GetAsync(url);

                if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new UnauthorizedAccessException();
                }

                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();

                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);
                ////_logger.LogInformation($"------------Exception At Get With Language {exceptionJson}--------");
                //Console.WriteLine(e);

                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }


        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, bool prodConfig = false)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/*+xml;version=5.1");
                _httpClient.DefaultRequestHeaders.Add("LanguageCode", "EN");
                var httpResponseMessage = await _httpClient.PostAsync(url, GetStringContent(input));
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);

                //_logger.LogError($"--------Exception at post with basic auth internally-------");
                //_logger.LogError($"----------{exceptionJson}---------------");
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, Language languageCode)
        {
            try
            {
                var lang = languageCode == Language.Ar ? "AR" : "EN";
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/*+xml;version=5.1");
                _httpClient.DefaultRequestHeaders.Add("LanguageCode", lang);
                var httpResponseMessage = await _httpClient.PostAsync(url, GetStringContent(input));
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                //_logger.LogInformation("----------Result Of Normal Post in Internal Http Client--------");
                //_logger.LogInformation(responseContentString);
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);

                //_logger.LogError($"--------Exception at post with basic auth internally-------");
                //_logger.LogError($"----------{exceptionJson}---------------");
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> Get<TOutput>(string url)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/*+xml;version=5.1");
                _httpClient.DefaultRequestHeaders.Add("LanguageCode", "EN");
                var httpResponseMessage = await _httpClient.GetAsync(url);
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);

                //_logger.LogError($"--------Exception at post with basic auth internally-------");
                //_logger.LogError($"----------{exceptionJson}---------------");

                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }
        public async Task<byte[]> GetAsByteArray<TOutput>(string url)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/*+xml;version=5.1");
                _httpClient.DefaultRequestHeaders.Add("LanguageCode", "EN");
                var httpResponseMessage = await _httpClient.GetAsync(url);
                var result = await httpResponseMessage.Content.ReadAsByteArrayAsync();
                return result;
            }
            catch (Exception e)
            {
                //var serializerSettings = new JsonSerializerSettings()
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //    Formatting = Formatting.Indented
                //};
                //var exception = new
                //{
                //    e.Message,
                //    e.StackTrace,
                //    e.InnerException
                //};
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);

                //_logger.LogError($"--------Exception at post with basic auth internally-------");
                //_logger.LogError($"----------{exceptionJson}---------------");

                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> PostFile<TOutput>(string url, Byte[] input, string mediatype)
        {
            var stream = new MemoryStream(input);

            HttpContent content = new StreamContent(stream);

            content.Headers.ContentType = new MediaTypeHeaderValue(mediatype);

            content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                FileName = Guid.NewGuid().ToString(),
                Name = "file",
            };

            MultipartFormDataContent form = new MultipartFormDataContent();

            form.Add(content);

            var response = await _httpClient.PostAsync(url, form);

            var responseContentString = response.Content.ReadAsStringAsync().Result;

            var result = JsonConvert.DeserializeObject<GlobalResponse>(responseContentString);

            var data = JsonConvert.DeserializeObject<TOutput>(result.Result.ToString());
            return data;
        }
        public async Task<TOutput> PostFiles<TOutput>(IFormFileCollection files, string url)
        {
            using (var client = new HttpClient())
            {
                using (var content = new MultipartFormDataContent())
                {
                    foreach (var file in files)
                    {
                        if (file.Length <= 0)
                            continue;

                        var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        content.Add(new StreamContent(file.OpenReadStream())
                        {
                            Headers =
                    {
                        ContentLength = file.Length,
                        ContentType = new MediaTypeHeaderValue(file.ContentType)
                    }
                        }, "File", fileName);
                    }
                    var httpResponseMessage = await client.PostAsync(url, content);
                    var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                    TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                    return result;
                }
                // }
            }
        }
        private void AddTokenToHeader()
        {
            //_httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (_httpContextAccessor.HttpContext != null)
            {
                var platfrom = _httpContextAccessor.HttpContext.Request.Headers["Platfrom"].ToString();


                if (!string.IsNullOrEmpty(platfrom))
                {
                    if (_httpClient.DefaultRequestHeaders.TryGetValues("Platfrom", out var values))
                    {
                        _httpClient.DefaultRequestHeaders.Remove("Platfrom");
                    }

                    _httpClient.DefaultRequestHeaders.Add("Platfrom", platfrom);
                }


                var requestId = _httpContextAccessor.HttpContext.Items["stc-request-id"]?.ToString();

                if (!string.IsNullOrEmpty(requestId))
                {
                    if (_httpClient.DefaultRequestHeaders.TryGetValues("stc-request-id", out var values))
                    {
                        _httpClient.DefaultRequestHeaders.Remove("stc-request-id");
                    }

                    _httpClient.DefaultRequestHeaders.Add("stc-request-id", requestId);
                }

                var accessToken = System.Text.RegularExpressions.Regex.Replace(_httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString(), "Bearer", "", RegexOptions.IgnoreCase);

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

        }

        private string GetBase64StringOfUserNameAndPassword(string userName, string password)
        {
            var byteArray = Encoding.ASCII.GetBytes($"{userName}:{password}");
            var base64String = Convert.ToBase64String(byteArray);
            return base64String;
        }



        private StringContent GetStringContent(object input)
        {
            var inputSerilized = JsonConvert.SerializeObject(input);

            var stringContent = new StringContent(inputSerilized, Encoding.UTF8, "application/json");

            return stringContent;
        }


    }
}
