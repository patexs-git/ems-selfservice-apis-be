using System.Collections.Generic;
using System.Linq;
using Youxel.Configurations;
using Youxel.Dtos;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;



namespace Youxel.Helpers.CustomError
{
    public static class IJusoorErrorHelper
    {

        private static List<Errors> GetAllErrors()
        {
            IConfigurationRoot root = AppSettingsConfigurations.ReadConfigurationFromAppSettings();
            var errors = root.GetSection("Errors");
            string filePath = errors["JsonErrorsPath"].ToLower();
            string json = SharedMethods.GetFileContent(filePath);
            return JsonConvert.DeserializeObject<List<Errors>>(json);

        }
        public static List<string> GetErrorDetailsByMessageId(string messageId)
        {
            var currentError = GetAllErrors().FirstOrDefault(m => m.Message_ID == messageId);
            return currentError == null ? null : new List<string> { currentError.Message_Description_EN, currentError.Message_Description_AR };
        }
    }
}
