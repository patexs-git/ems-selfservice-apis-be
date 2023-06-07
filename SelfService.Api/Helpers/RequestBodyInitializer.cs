using System.IO;
using System.Text;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Http;


namespace SelfService.Api.Helpers
{
    /// <summary>
    /// Telemetry Initializer to read request body
    /// </summary>
    public class RequestBodyInitializer : ITelemetryInitializer
    {
        readonly IHttpContextAccessor _httpContextAccessor;

        /// <inheritdoc />
        public RequestBodyInitializer(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <inheritdoc />
        public void Initialize(ITelemetry telemetry)
        {
            if (telemetry is RequestTelemetry requestTelemetry)
            {
                if ((_httpContextAccessor.HttpContext.Request.Method == HttpMethods.Post ||
                     _httpContextAccessor.HttpContext.Request.Method == HttpMethods.Put) &&
                    _httpContextAccessor.HttpContext.Request.Body.CanRead)
                {
                    const string jsonBody = "JsonBody";

                    if (requestTelemetry.Properties.ContainsKey(jsonBody))
                    {
                        return;
                    }

                    ////Allows re-usage of the stream
                    //_httpContextAccessor.HttpContext.Request.EnableRewind();

                    //var stream = new StreamReader(_httpContextAccessor.HttpContext.Request.Body);
                    //var body = stream.ReadToEnd();

                    ////Reset the stream so data is not lost
                    //_httpContextAccessor.HttpContext.Request.Body.Position = 0;
                    var body = RequestBodyReader.GetRawBodyString(_httpContextAccessor.HttpContext, Encoding.UTF8);
                    requestTelemetry.Properties.Add(jsonBody, body);
                }
            }
        }
    }


    /// <summary>
    /// 
    /// </summary>
    public static class RequestBodyReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static string GetRawBodyString(this HttpContext httpContext, Encoding encoding)
        {
            try
            {
                var body = "";
                if (httpContext.Request.ContentLength == null || !(httpContext.Request.ContentLength > 0) ||
                    !httpContext.Request.Body.CanSeek) return body;
                httpContext.Request.EnableBuffering();
                httpContext.Request.Body.Seek(0, SeekOrigin.Begin);
                using (var reader = new StreamReader(httpContext.Request.Body, encoding, true, 1024, true))
                {
                    body = reader.ReadToEnd();
                }
                httpContext.Request.Body.Position = 0;
                return body;
            }
            catch { return null; }
        }
    }
}

