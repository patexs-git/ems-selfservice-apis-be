using System.IO;
using Microsoft.Extensions.Configuration;

namespace Youxel.Helpers.AppSettingsHelper
{
    public static  class AppSettingConfig
    {
        static AppSettingConfig()
        {
            
            if (AppSetting == null)
            {
                var configurationBuilder = new ConfigurationBuilder();
                var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
                configurationBuilder.AddJsonFile(path, false);
                AppSetting = configurationBuilder.Build();
            }

        }
        public static IConfigurationRoot AppSetting{ get; }
    }
}
