using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Youxel.Helpers.HttpClientHelper.ExternalHelper
{
    public class ExternalHttpClient : IExternalHttpClient
    {
        public readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ExternalHttpClient> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey, _prodApiKey;
        private readonly string _username, _prodUsername;
        private readonly string _password, _prodPassword;

        public ExternalHttpClient(ILogger<ExternalHttpClient> logger, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
            _apiKey = _configuration["IjusoorMiddelwareSettings:ApiKey"];
            _username = _configuration["IjusoorMiddelwareSettings:Username"];
            _prodUsername = _configuration["IjusoorMiddelwareSettings:Production_Username"];
            _password = _configuration["IjusoorMiddelwareSettings:Password"];
            _prodPassword = _configuration["IjusoorMiddelwareSettings:Production_Password"];
            _prodApiKey = _configuration["IjusoorMiddelwareSettings:Production_ApiKey"];
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string accessToken)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                ////_logger.LogInformation("---Start Logging Into Post With Token and api key ---");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", accessToken);
                httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", xGatewayApiKey);
                ////_logger.LogInformation($"---Url: {url}  ApiKey {xGatewayApiKey} --------");
                ////_logger.LogInformation($"---Input: {JsonConvert.SerializeObject(input)}------------");


                var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));

                ////_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                ////_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                ////_logger.LogInformation($"---Http Response :" + responseContentString);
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
                //var exception = new { e.Message, e.StackTrace, e.InnerException };
                //var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);
                ////_logger.LogInformation($"--------Exception At Post With Token-------");
                ////_logger.LogInformation($"----------{exceptionJson}---------------");

                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw;
            }
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string accessToken)
        {
            try
            {
                //var client = new HttpClient();
                var httpClient = _httpClientFactory.CreateClient();

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", accessToken);
                httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", _apiKey);
                ////_logger.LogInformation($"---Logging in post with access Token Only---------");
                ////_logger.LogInformation($"---Url:" + url);
                ////_logger.LogInformation($"---Input: " + JsonConvert.SerializeObject(input));
                var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                ////_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                ////_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                ////_logger.LogInformation($"---Http Response:" + responseContentString);
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }

        public async Task<TOutput> PostWithoutToken<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string username, string password)
        {
            try
            {
                //var client = new HttpClient();
                var httpClient = _httpClientFactory.CreateClient();
                if (_configuration["Release_Environment"].ToLower() == "production")
                {
                    //var gatewayApiKey = _configuration["IjusoorMiddelwareSettings:Production_ApiKey"];
                    //var username = _configuration["IjusoorMiddelwareSettings:Production_Username"];
                    //var password = _configuration["IjusoorMiddelwareSettings:Production_password"];

                    httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(username, password));
                    httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", xGatewayApiKey);
                    ////_logger.LogInformation($"---Logging in post without token and with api key ------------");
                    ////_logger.LogInformation($"---Url:" + url);
                    ////_logger.LogInformation($"---Input: " + JsonConvert.SerializeObject(input));

                    var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                    ////_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                    ////_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");

                    var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();

                    ////_logger.LogInformation($"---Http Response:" + responseContentString);

                    TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                    return result;
                }
                else
                {
                    httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", xGatewayApiKey);
                    ////_logger.LogInformation($"---Url:" + url);
                    ////_logger.LogInformation($"---Input: " + JsonConvert.SerializeObject(input));
                    var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                    var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                    ////_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                    ////_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                    ////_logger.LogInformation($"---Http Response:" + responseContentString);
                    TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                    return result;
                }
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, string xGatewayApiKey, string userName, string password)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();

                //_logger.LogInformation($"---Logging in post with api key and user name and password -----------");
                //var client = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(userName, password));
                httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", xGatewayApiKey);
                //_logger.LogInformation($"---Url: {url}  --ApiKey {xGatewayApiKey} --------");
                //_logger.LogInformation($"---Input: " + JsonConvert.SerializeObject(input));
                var inp = JsonConvert.SerializeObject(input);
                var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                //_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                //_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                //_logger.LogInformation($"---Http Response :" + responseContentString);
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }
        public async Task<TOutput> PostWithHeaders<TOutput, TInput>(string url, TInput input, List<Dictionary<string, string>> Headers)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();

                foreach (var item in Headers)
                {
                    foreach (var header in item)
                    {
                        httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                    }
                }
                var inp = JsonConvert.SerializeObject(input);
                var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }
        public async Task<TOutput> GetWithHeaders<TOutput>(string url, List<Dictionary<string, string>> Headers)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                foreach (var item in Headers)
                {
                    foreach (var header in item)
                    {
                        httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                    }
                }
                var httpResponseMessage = await httpClient.GetAsync(url);
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }


        public async Task<TOutput> Get<TOutput>(string url, Language languageCode /*params string[] parameters*/)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(_username, _password));
                httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", _apiKey);
                var httpResponseMessage = await httpClient.GetAsync(url);
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }

        }

        public async Task<TOutput> Get<TOutput>(string url)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                //_logger.LogInformation($"---Logging in Get With Url Only");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(_username, _password));
                httpClient.DefaultRequestHeaders.Add("LanguageCode", "En");
                httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", _apiKey);
                var httpResponseMessage = await httpClient.GetAsync(url);
                //_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                //_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                //_logger.LogInformation($"---Http Response :" + responseContentString);
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {

                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }

        }


        public async Task<TOutput> GetWithJWTToken<TOutput>(string url, string token)
        {
            var httpClient = _httpClientFactory.CreateClient();
            //_logger.LogInformation($"---Logging in Get With Url and JWT Token");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token);
            httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", _apiKey);
            var httpResponseMessage = await httpClient.GetAsync(url);
            //_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
            //_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
            var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
            //_logger.LogInformation($"---Http Response :" + responseContentString);
            TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
            return result;
        }


        /// <summary>
        /// Don't use this api it created to test sms production stc api on sit
        /// </summary>
        /// <typeparam name="TOutput"></typeparam>
        /// <typeparam name="TInput"></typeparam>
        /// <param name="url"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<TOutput> PostTestForProduction<TOutput, TInput>(string url, TInput input)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword("jusoor", "jusoor9988"));
                httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", "d72d8151-5013-40ad-a746-0f1e23ace3ec");
                //_logger.LogInformation($"---Url: {url} UserName {_username} Password {_password} ApiKey {_apiKey} ---");
                //_logger.LogInformation($"---Input: " + JsonConvert.SerializeObject(input));
                var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                //_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                //_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                //_logger.LogInformation($"---String Result:" + responseContentString);
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<TOutput> Post<TOutput, TInput>(string url, TInput input, bool prodConfig = false)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                if (prodConfig)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(_prodUsername, _prodPassword));
                    httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", _prodApiKey);
                }
                else
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GetBase64StringOfUserNameAndPassword(_username, _password));
                    httpClient.DefaultRequestHeaders.Add("x-Gateway-APIKey", _apiKey);
                }
                //_logger.LogInformation($"---Url: {url} UserName {_username} Password {_password} ApiKey {_apiKey} ---");
                //_logger.LogInformation($"---Input: " + JsonConvert.SerializeObject(input));
                var httpResponseMessage = await httpClient.PostAsync(url, GetStringContent(input));
                //_logger.LogInformation($"---Request Status {httpResponseMessage.StatusCode.ToString()}---");
                //_logger.LogInformation($"---Request Message {httpResponseMessage.RequestMessage} IsSuccess {httpResponseMessage.IsSuccessStatusCode} Reason Phrase {httpResponseMessage.ReasonPhrase} Status { httpResponseMessage.StatusCode}");
                var responseContentString = await httpResponseMessage.Content.ReadAsStringAsync();
                //_logger.LogInformation($"---String Result:" + responseContentString);
                TOutput result = JsonConvert.DeserializeObject<TOutput>(responseContentString);
                return result;
            }
            catch (Exception e)
            {
                string exceptionJson = SharedMethods.SerializeObjectException(e, url);
                _logger.LogError($"----------ReturnPostWithBasicAuth :ERROR: ------{exceptionJson}---------------");
                throw e;
            }
        }

        public Task<TOutput> Post<TOutput, TInput>(string url, TInput input, Language languageCode)
        {
            throw new NotImplementedException();
        }

        private string GetBase64StringOfUserNameAndPassword(string userName, string password)
        {
            var byteArray = Encoding.ASCII.GetBytes($"{userName}:{password}");
            var base64String = Convert.ToBase64String(byteArray);
            return base64String;
        }

        public Task<TOutput> Post<TOutput>(string url)
        {
            throw new NotImplementedException();
        }

        private StringContent GetStringContent(object input)
        {
            var inputSerilized = JsonConvert.SerializeObject(input);

            var stringContent = new StringContent(inputSerilized, Encoding.UTF8, "application/json");

            return stringContent;
        }
    }
}
