using Microsoft.Extensions.Configuration;


namespace SelfService.Domain.IntegrationUrls
{
    public class MicroServicesUrls
    {
        private readonly IConfiguration _configuration;

        private readonly string _formBuilderBaseUrl;
        private readonly string _fileManagerBaseUrl;
        private readonly string _userManagerBaseUrl;
        private readonly string _selfServiceBaseUrl;
        private readonly string _notificationBaseUrl;
        private readonly string _templateBaseUrl;
        private readonly string _businessServiceBaseUrl;
        private readonly string _oracleServiceBaseUrl;
        private readonly string _listOfValuesBaseUrl;
        public MicroServicesUrls(IConfiguration configuration)
        {
            _configuration = configuration;
            _formBuilderBaseUrl = _configuration["MicroServicesBaseUrls:FormBuilderService"];
            _fileManagerBaseUrl = _configuration["MicroServicesBaseUrls:FileManagerService"];
            _userManagerBaseUrl = _configuration["MicroServicesBaseUrls:UserManagerService"];
            _selfServiceBaseUrl = _configuration["MicroServicesBaseUrls:SelfService"];
            _notificationBaseUrl = _configuration["MicroServicesBaseUrls:NotificationService"];
            _templateBaseUrl = _configuration["MicroServicesBaseUrls:Template"];
            _businessServiceBaseUrl = _configuration["MicroServicesBaseUrls:BusinessService"];
            _oracleServiceBaseUrl = _configuration["MicroServicesBaseUrls:OracleService"];
            _listOfValuesBaseUrl = _configuration["MicroServicesBaseUrls:ListOfValuesBaseUrl"];
        }
        /* Form Service Urls */
        public string _userManagerUrl => _configuration["MicroServicesBaseUrls:UserManagerService"];
        public string GetFormUrl =>
            _formBuilderBaseUrl + _configuration["MicroServicesEndPoints:FormBuilder:GetFormByCode"];
        public string GetEditFormUrl =>
            _formBuilderBaseUrl + _configuration["MicroServicesEndPoints:FormBuilder:GetEditForm"];

        public string GetViewFormUrl =>
            _formBuilderBaseUrl + _configuration["MicroServicesEndPoints:FormBuilder:GetViewForm"];
        /* File Service Urls */


        public string UploadAsBytesWithBasicAuthUrl => _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:UploadFileBytesBasic"];
        public string DownloadFile => _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:FileStorage"];

        public string GenerateToken => _fileManagerBaseUrl +
                                       _configuration["MicroServicesEndPoints:FileManager:GenerateToken"];

        public string GetImageAsBase64 =>
            _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:GetImageAsBase64"];
        public string GetFileListAsBase64 =>
            _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:GetFileListAsBase64"];

        public string GetAttachmentById => _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:FileStorage"];
        /* User Manager Service Urls */

        public string GetUserProfileByUsername => _userManagerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetProfileByUsername"];


        public string GetUserImageByMail => _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:GetUserImageByMail"];

        public string GetUsersByIds => _userManagerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetUsersByIds"];
        public string GetEmployeesUnderDepartmentCode => _userManagerBaseUrl + _configuration["MicroServicesEndPoints:UserManager:GetEmployeesUnderDepartmentCode"];

        public string GetEmployeesByEmails => _userManagerBaseUrl +
                                              _configuration["MicroServicesEndPoints:UserManager:GetEmployeesByEmails"];
        public string GetUserInfo => _userManagerBaseUrl +
                                      _configuration["MicroServicesEndPoints:UserManager:GetUserInfo"];
        public string GetMyTeamInfo => _userManagerBaseUrl +
                                              _configuration["MicroServicesEndPoints:UserManager:GetMyTeamInfo"];
        public string GetAllMyTeamInfo => _userManagerBaseUrl +
                                              _configuration["MicroServicesEndPoints:UserManager:GetAllMyTeamInfo"];
        public string GetUserProfileDetails => _userManagerBaseUrl +
                                        _configuration["MicroServicesEndPoints:UserManager:GetUserProfileDetails"];
        public string GetHolidays => _userManagerBaseUrl +
                                      _configuration["MicroServicesEndPoints:UserManager:GetHolidays"];
        public string IsUserInRole => _userManagerBaseUrl +
                                              _configuration["MicroServicesEndPoints:UserManager:IsUserInRole"];
        public string GetEmployeesByLevel => _configuration["GAZTMiddlewareServicesUrls:GetEmployeesByLevel"];

        public string GetSurveyById => _selfServiceBaseUrl +
                                       _configuration["MicroServicesEndPoints:SelfService:GetSurveyById"];

        public string SendSurveyEmail => _notificationBaseUrl +
                                         _configuration["MicroServicesEndPoints:NotificationService:SendSurveyEmail"];
        public string SendEmailWithTemplate => _notificationBaseUrl +
                                               _configuration["MicroServicesEndPoints:NotificationService:SendEmailWithTemplate"];
        public string SendEmailTemplate => _notificationBaseUrl +
                                            _configuration["MicroServicesEndPoints:NotificationService:SendEmailTemplate"];
        public string NotificationInApp => _notificationBaseUrl +
                                          _configuration["MicroServicesEndPoints:NotificationService:NotificationInApp"];

        public string SendGenericEmail => _notificationBaseUrl +
                                          _configuration["MicroServicesEndPoints:NotificationService:SendGenericEmail"];
        public string SubmitSurvey => _configuration["GAZTMiddlewareServicesUrls:SubmitSurvey"];

        public string GetTemplateAsString => _templateBaseUrl +
                                            _configuration["MicroServicesEndPoints:Template:GetTemplateAsString"];
        public string GetTemplateAsBase64 => _templateBaseUrl +
                                             _configuration["MicroServicesEndPoints:Template:GetTemplateAsBase64"];
        public string GenerateHtmlAsPdfBase64 => _templateBaseUrl +
                                             _configuration["MicroServicesEndPoints:Template:GenerateHtmlAsPdfBase64"];

        public string SetAdditionalFormData => _businessServiceBaseUrl +
                                             _configuration["MicroServicesEndPoints:BusinessService:AddAddtionalFormData"];
        public string UpdateRequest => _businessServiceBaseUrl +
                                             _configuration["MicroServicesEndPoints:BusinessService:UpdateRequest"];
        public string UpdateRequestAction => _businessServiceBaseUrl +
                                             _configuration["MicroServicesEndPoints:BusinessService:UpdateRequestAction"];


        public string AddSpecialCircumstancesTransferRequestUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:AddSpecialCircumstancesTransferRequest"];
        public string AdminDashboardUpdateRequestUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:AdminDashboardUpdateRequest"];
        public string UpdateSpecialCircumstancesTransferRequestUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:UpdateSpecialCircumstancesTransferRequest"];
        public string UpdateSpecialCircumstancesTransferRequestStatusUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:UpdateSpecialCircumstancesTransferRequestStatus"];
        public string UpdateMedicalRiskForSpecialCircumstancesTransferRequestUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:UpdateMedicalRiskForSpecialCircumstancesTransferRequest"];
        public string UpdateSpecialCircumstancesTransferRequestScoreUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:UpdateSpecialCircumstancesTransferRequestScore"];
        public string AddTaskActionUrl => _oracleServiceBaseUrl + _configuration["MicroServicesEndPoints:OracleService:AddTaskAction"];
        public string GetValuesByListCode => _listOfValuesBaseUrl + _configuration["MicroServicesEndPoints:ListOvVlauesService:GetValuesByListCode"];
        public string UploadFileEmsUrl => _fileManagerBaseUrl + _configuration["MicroServicesEndPoints:FileManager:UploadFileEms"];


    }
}
