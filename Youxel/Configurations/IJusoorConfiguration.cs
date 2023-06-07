using System.IO;
using Microsoft.Extensions.Configuration;

namespace Youxel.Configurations
{
    public class IJusoorConfiguration
    {
        private readonly IConfiguration _configuration;
        private readonly string _microserviceSectionName = "microservices";
        private readonly string _usermanagementMicorService = "usermanagement";
        public IJusoorConfiguration(IConfiguration configuration)
        {
            _configuration = configuration;
        }

      

        public string UserManagementMicroserviceAPI
        {
            get { return _configuration[$"{_microserviceSectionName}.{_usermanagementMicorService}"]; }
        }
    }
}