using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Youxel.Middlewares
{
    public class CurrentCultureMiddleware
    {
        private readonly RequestDelegate _next;

        public CurrentCultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var lang = context.Request.Headers["LanguageCode"].ToString();

            string firstLanguage = lang.Split(',').FirstOrDefault().ToLower();
            //switch culture
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(firstLanguage == "en" ? "en-US" : "ar-SA");
            Thread.CurrentThread.CurrentCulture.DateTimeFormat = new CultureInfo("en-US").DateTimeFormat;
            Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentUICulture.DateTimeFormat = Thread.CurrentThread.CurrentCulture.DateTimeFormat;

            await _next(context);
        }

        
    }
}
