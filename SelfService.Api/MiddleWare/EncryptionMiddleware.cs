using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using ServiceStack.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace SelfService.Api.MiddleWare
{
    public class EncryptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string EncryptKey = "d2045cf1f7c8457e";
        private readonly string EncryptIV = "2d280a9a9314cd09";
        public EncryptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        // Whenever we call any action method then call this before call the action method
        public async Task Invoke(HttpContext httpContext)
        {
            List<string> excludeURL = GetIncludeURLList();
            if (IsIncludedUrl(httpContext.Request.Path.Value, excludeURL))
            {
                if (httpContext.Request.Method == HttpMethods.Post)
                {
                    var body = DecryptStream(httpContext.Request.Body);
                    httpContext.Request.Body = body;
                }
                else if (httpContext.Request.Method == HttpMethods.Get)
                {
                    if (httpContext.Request.QueryString.HasValue)
                    {
                        string decryptedString = DecryptString(httpContext.Request.QueryString.Value.Substring(1));
                        httpContext.Request.QueryString = new QueryString($"?{decryptedString}");
                    }
                    else
                    {

                        string[] urlSegments = httpContext.Request.Path.Value.Split('/');
                        int idIndex = urlSegments.Length - 1;

                        if (idIndex >= 0)
                        {
                            string id = urlSegments[idIndex];
                            byte[] decodedBytes = Convert.FromBase64String(id);
                            string decodedString = System.Text.Encoding.UTF8.GetString(decodedBytes);

                            string encryptedId = DecryptString(decodedString);

                            // Replace the original id with the encrypted id in the URL segments
                            urlSegments[idIndex] = encryptedId;

                            // Join the URL segments back to form the updated URL
                            string encryptedURL = string.Join('/', urlSegments);

                            // Update the request URL
                            httpContext.Request.Path = new PathString(encryptedURL);
                        }
                    }
                }

            }
            await _next(httpContext);
        }
        // This function is not needed but if we want anything to encrypt then we can use
        private CryptoStream EncryptStream(Stream responseStream)
        {
            Aes aes = GetEncryptionAlgorithm();
            ToBase64Transform base64Transform = new ToBase64Transform();
            CryptoStream base64EncodedStream = new CryptoStream(responseStream, base64Transform, CryptoStreamMode.Write);
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            CryptoStream cryptoStream = new CryptoStream(base64EncodedStream, encryptor, CryptoStreamMode.Write);
            return cryptoStream;
        }
        static byte[] Encrypt(string plainText)
        {
            byte[] encrypted;
            using (AesManaged aes = new AesManaged())
            {
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                            sw.Write(plainText);
                        encrypted = ms.ToArray();
                    }
                }
            }
            return encrypted;
        }
        // This are main functions that we decrypt the payload and  parameter which we pass from the angular service.
        private Stream DecryptStream(Stream cipherStream)
        {
            Aes aes = GetEncryptionAlgorithm();
            FromBase64Transform base64Transform = new FromBase64Transform(FromBase64TransformMode.IgnoreWhiteSpaces);
            CryptoStream base64DecodedStream = new CryptoStream(cipherStream, base64Transform, CryptoStreamMode.Read);
            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            CryptoStream decryptedStream = new CryptoStream(base64DecodedStream, decryptor, CryptoStreamMode.Read);
            return decryptedStream;
        }
        private string DecryptString(string cipherText)
        {
            Aes aes = GetEncryptionAlgorithm();
            byte[] buffer = Convert.FromBase64String(cipherText);
            MemoryStream memoryStream = new MemoryStream(buffer);
            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
            StreamReader streamReader = new StreamReader(cryptoStream);
            return streamReader.ReadToEnd();
        }
        // We have to use same KEY and IV as we use for encryption in angular side.

        private Aes GetEncryptionAlgorithm()
        {
            Aes aes = Aes.Create();
            var secret_key = Encoding.UTF8.GetBytes(EncryptKey);
            var initialization_vector = Encoding.UTF8.GetBytes(EncryptIV);
            aes.Key = secret_key;
            aes.IV = initialization_vector;
            return aes;
        }
        // This are excluded URL from encrypt- decrypt that already we added in angular side and as well as in ASP.NET CORE side.
        private List<string> GetIncludeURLList()
        {
            List<string> excludeURL = new List<string>();
            excludeURL.Add("/Api/Request/InitiateRequest/");
            excludeURL.Add("/Api/Request/GetById/");
            excludeURL.Add("/Api/RequestComments/GetByRequestId/");
            excludeURL.Add("/Api/Tasks/GetById/");
            excludeURL.Add("/Api/delegations/add-update-portal");
            excludeURL.Add("/Api/Dependent/GetDependents");
            excludeURL.Add("/Api/Tasks/ExecuteAction");
            return excludeURL;
        }
        // Check if the URL matches any excluded pattern
        private bool IsIncludedUrl(string url, List<string> excludeURL)
        {
            return excludeURL.Any(excludedPattern => url.ToLower().StartsWith(excludedPattern.ToLower()));
        }
    }
}

