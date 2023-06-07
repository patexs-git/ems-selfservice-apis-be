using Youxel.Dtos;

namespace Youxel.ServiceCatalog
{
    public class UserManagementServiceBuilder : IUserManagementServiceBuilder
    {
        private readonly IjusoorMicroservicesUrls _url;
        private readonly IjusoorMiddlewareServiceUrls _urls;
        
        public UserManagementServiceBuilder(IjusoorMicroservicesUrls url, IjusoorMiddlewareServiceUrls urls)
        {
            _url = url;
            _urls = urls;
        }
        public string GetUserDetailsServiceRequest(string email)
        {
            var serviceBaseUrl = _url.GetUserDetailsServiceUrl;
            var requestUrl = $"{serviceBaseUrl}?email={email}";
            return requestUrl;
        }
        public string GetUserProfile()
        {
            var serviceBaseUrl = _url.UserProfile;
          
            return serviceBaseUrl;
        }
        public string GetEmployeesServiceRequest()
        {
            var requestUrl = _url.GetEmployeesServiceUrl;
            return requestUrl;
        }

        public string GetRelationServiceRequest()
        {
            var requestUrl = _url.GetRelationServiceUrl;
            return requestUrl;
        }

        public string GetSubOrdinatesServiceRequest()
        {
            var requestUrl = _url.GetSubOrdinatesServiceUrl;
            return requestUrl;
        }

        public string GetUserImage()
        {
            var requestUrl = _urls.ReadImage;
            return requestUrl;
        }

    }
}