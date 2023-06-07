using Microsoft.Extensions.Configuration;

namespace Youxel.ServiceCatalog
{
    public class IjusoorMicroservicesUrls
    {
        private readonly IConfiguration _configuration;
        private readonly string _userMangerBaseUrl;
        private readonly string _selfServiceBaseUrl;
        private readonly string _templateBaseUrl;
        private readonly string _listofValues;
        private readonly string _fileManager;

        public IjusoorMicroservicesUrls(IConfiguration configuration)
        {
            _configuration = configuration;
            _userMangerBaseUrl = _configuration["MicroServicesBaseUrls:UserManagerService"];
            _selfServiceBaseUrl = _configuration["MicroServicesBaseUrls:SelfService"];
            _templateBaseUrl = _configuration["MicroServicesBaseUrls:TemplateService"];
            _listofValues = _configuration["MicroServicesBaseUrls:ListOfValues"];
            _fileManager = _configuration["MicroServicesBaseUrls:FileManagerService"];
        }


        public string GetPersonBriefDetailsServiceUrl => _configuration["MicroServicesUrls:GetPersonBriefDetailsServiceUrl"];
        public string GetUserDetailsServiceUrl => _configuration["MicroServicesUrls:GetUserDetailsServiceUrl"];
        public string UserProfile => _configuration["MiddlewareServicesUrls:GetUserProfileContentWebSite"];
        public string GetRelationServiceUrl => _configuration["MicroServicesUrls:GetRelation"];
        public string GetRelationByEmail => _configuration["MicroServicesUrls:GetRelationByEmail"];
        public string GetSubOrdinatesServiceUrl => _configuration["MicroServicesUrls:GetSubOrdinates"];
        public string GetEmployeesServiceUrl => _configuration["MicroServicesUrls:UserMangerSearchEmployees"];
        public string GetListOfValuePerServiceControl => _configuration["MicroServicesUrls:GetListOfValuePerServiceControl"];
        public string GetBankAccount => _configuration["MicroServicesUrls:GetBankAccount"];
        public string ContentWebSiteBookmarks => _configuration["ExternalServicesUrls:ContentWebSiteBookmarks"];
        public string BookmarksIDs => _configuration["ExternalServicesUrls:BookmarksIDs"];
        public string MyRequests => _configuration["ExternalServicesUrls:MyRequests"];
        public string PendingMyActions => _configuration["ExternalServicesUrls:PendingMyActions"];
        public string UploadFile => _configuration["MicroServicesUrls:UploadFile"];
        public string SendNotification => _configuration["MicroServicesUrls:SendNotification"];
        public string GetFile => _configuration["MicroServicesUrls:GetFile"];
        public string GetFileBytes => _configuration["MicroServicesUrls:GetFileBytes"];
        public string GetProfile => _userMangerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetProfile"];
        public string GetFullEmpDetailsByEmail => _userMangerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetFullEmpDetailsByEmail"];
        public string CheckConcurrentRequest => _selfServiceBaseUrl + _configuration["MicroServicesEndPoints:SelfService:CheckConcurrentRequest"];
        public string RefreshPermissions => _userMangerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:RefreshPermissions"];
        public string GetTemplateAsBase64 => _templateBaseUrl + _configuration["MicroServicesEndPoints:Template:GetTemplateAsBase64"];
        public string GetUserPermissionsList => _userMangerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetUserPermissionsList"];
        public string GetRangeEmployeeDetails => _userMangerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetRangeEmployeeDetails"];
        public string GetValuesOfSenderByGroupId => _listofValues + _configuration["MicroServicesEndPoints:ListofValues:GetValuesByGroupId"];
        public string GetUserDevices => _configuration["MicroServicesUrls:GetUserDevices"];
        public string getUserUpdatedProfile => _configuration["MicroServicesUrls:UpdatedProfile"];
        public string getUserStatus => _configuration["MicroServicesUrls:UserStatus"];
        public string UploadFileInBytes => _fileManager + _configuration["MicroServicesEndPoints:FileManager:UploadFileInBytes"];
        public string GetStcItAccessServicesReport => _selfServiceBaseUrl + _configuration["MicroServicesEndPoints:SelfService:GetStcItAccessServicesReport"];
        public string GetProfileByPersonId => _userMangerBaseUrl + _configuration["MicroServicesEndPoints:userManager:GetProfileByPersonId"];
    }
}
