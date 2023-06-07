using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Newtonsoft.Json;
using Xunit;
using Xunit.Abstractions;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;
using Youxel.Responses;
using StringDictionary = ServiceStack.StringDictionary;

namespace SelfService.Test.Helpers
{
    public static class CommonHelper
    {
        public static IConfiguration GetConfigurations(StringDictionary appSetting)
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(appSetting)
                .Build();
        }

        public static T CheckIsOkAndReturnDataReference<T>(IActionResult result) where T : class
        {
            Assert.IsType<OkObjectResult>(result);
            var okObject = result as OkObjectResult;
            var apiResponse = okObject?.Value as ApiResponse;
            Assert.IsType<ApiResponse>(apiResponse);
            var youxelResult = apiResponse.Result as Result;
            var data = (T)youxelResult.Data;
            Assert.IsType<T>(data);
            return data;
        }

        public static string CheckIsOkFail(IActionResult result) 
        {
            Assert.IsType<OkObjectResult>(result);
            var okObject = result as OkObjectResult;
            var apiResponse = okObject?.Value as ApiResponse;
            Assert.IsType<ApiResponse>(apiResponse);
            Assert.False(apiResponse.Success);
            return apiResponse.Message;
        }

        public static (T,string) CheckIsOkFailAndReturnDataReference<T>(IActionResult result) where T : class
        {
            Assert.IsType<OkObjectResult>(result);
            var okObject = result as OkObjectResult;
            var apiResponse = okObject?.Value as ApiResponse;
            Assert.IsType<ApiResponse>(apiResponse);
            Assert.False(apiResponse.Success);
            var youxelResult = apiResponse.Result as Result;
            var data = (T)youxelResult.Data;
            Assert.IsType<T>(data);
            return (data,apiResponse.Message);
        }

        public static T CheckIsOkAndReturnDataValue<T>(IActionResult result)  where T :struct
        {
            Assert.IsType<OkObjectResult>(result);
            var okObject = result as OkObjectResult;
            var apiResponse = okObject?.Value as ApiResponse;
            Assert.IsType<ApiResponse>(apiResponse);
            var youxelResult = apiResponse.Result as Result;
            var data = (T)youxelResult.Data ;
            Assert.IsType<T>(data);
            return data;

        }
        
        /*
        public static string CheckIsErrorAndReturnData(IActionResult result,string errorStatus="404")
        {
            Assert.IsType<ErrorObjectResult>(result);
            var errorObject = result as ErrorObjectResult;
            var apiResponse = errorObject?.Value as ApiResponse;
            Assert.IsType<ApiResponse>(apiResponse);
            Assert.False(apiResponse.Success);
            Assert.Equal(errorStatus,apiResponse.);
            return apiResponse.Message;
        }
       */

        public static void WriteLineSerializeObject(this ITestOutputHelper output, object obj)
        {
            output.WriteLine("\n");
            output.WriteLine(JsonConvert.SerializeObject(obj, new JsonSerializerSettings
            {
                Formatting = Formatting.Indented
            }));
        }

        #region Mocking

        public static void GetWithHeaders<T>(this Mock<IExternalHttpClient> mock, T returnData)
        {
            mock.Setup(c =>
                c.GetWithHeaders<T>(It.Is<string>(t => t == null),
                    It.IsAny<List<Dictionary<string, string>>>())).Throws(new Exception("Invalid url"));
            mock.Setup(c =>
                c.GetWithHeaders<T>(It.Is<string>(t => t != null),
                    It.IsAny<List<Dictionary<string, string>>>())).Returns(() => Task.FromResult(returnData));
        }

        public static void GetWithHeadersException<T>(this Mock<IExternalHttpClient> mock, Exception exception = null)
        {
            mock.Setup(c =>
                    c.GetWithHeaders<T>(It.IsAny<string>(),
                        It.IsAny<List<Dictionary<string, string>>>()))
                .Throws(exception ?? new Exception("Get With Headers Exception"));
        }

        public static void AddMockHttpContext(this ControllerBase controller, params Claim[] claims)
        {
            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockHttpContextAccessor.SetupGet(c => c.HttpContext).Returns(() =>
            {
                var defaultHttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new List<ClaimsIdentity>
                    {
                        new ClaimsIdentity(claims)
                    })
                };
                return defaultHttpContext;
            });

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContextAccessor.Object.HttpContext
            };
        }

        public static void AddMockHttpContext(this ControllerBase controller,IHeaderDictionary headers, params Claim[] claims)
        {

            var mockHttpContextAccessor = GetHttpContextAccessorMock(headers, claims);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = mockHttpContextAccessor.HttpContext
            };
        }

        public static IHttpContextAccessor GetHttpContextAccessorMock(IHeaderDictionary headers, params Claim[] claims)
        {
            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockHttpContextAccessor.SetupGet(c => c.HttpContext).Returns(() =>
            {
                var defaultHttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new List<ClaimsIdentity>
                    {
                        new ClaimsIdentity(claims)
                    }),
                };
                foreach (var header in headers)
                {
                    defaultHttpContext.HttpContext.Request.Headers[header.Key] = header.Value;
                }
                return defaultHttpContext;
            });
            return mockHttpContextAccessor.Object;
        }
        #endregion Mocking
    }
}