using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Youxel.BusinessMessages.Model;
using Youxel.Helpers.AppSettingsHelper;

namespace Youxel.BusinessMessages
{
    public class SystemMessages
    {
        public static string GetErrorMessage(string erroreCode)
        {
            var currentError = GetAllErrors().FirstOrDefault(m => m.Message_ID == erroreCode);
            return currentError == null ? null : Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en" ? currentError.Message_Description_EN : currentError.Message_Description_AR;
        }

        private static List<Message> GetAllErrors()
        {
            IConfigurationRoot root = AppSettingConfig.AppSetting;
            var errors = root.GetSection("SystemMessages");
            string filePath = errors["JsonErrorsPath"].ToLower();
            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Message>>(json);

        }

        public static string GetSuccessMessage(string erroreCode)
        {
            var currentSuccess = GetAllSuccess().FirstOrDefault(m => m.Message_ID == erroreCode);
            return currentSuccess == null ? null : Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en" ? currentSuccess.Message_Description_EN : currentSuccess.Message_Description_AR;
        }

        private static List<Message> GetAllSuccess()
        {
            IConfigurationRoot root = AppSettingConfig.AppSetting;
            var success = root.GetSection("SystemMessages");
            string filePath = success["JsonSuccessPath"].ToLower();
            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Message>>(json);
        }


    }
}
