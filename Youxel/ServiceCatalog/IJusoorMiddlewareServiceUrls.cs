using Microsoft.Extensions.Configuration;

namespace Youxel.ServiceCatalog
{
    public class IjusoorMiddlewareServiceUrls
    {
        private readonly IConfiguration _configuration;

        public IjusoorMiddlewareServiceUrls(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public string BpmInitiateBpmFlowUrl => _configuration["MiddlewareServicesUrls:BpmInitiateBpmFlowUrl"];
        public string GetProfileByPersonId => _configuration["MiddlewareServicesUrls:GetProfileByPersonId"];
        public string BpmGetMyTasksUrl => _configuration["MiddlewareServicesUrls:BpmGetMyTasksUrl"];
        public string BpmCompleteTaskUrl => _configuration["MiddlewareServicesUrls:BpmCompleteTaskUrl"];
        public string GetProfileWithJwt => _configuration["MiddlewareServicesUrls:GetProfileWithJwt"];
        public string GetPersonBriefDetails => _configuration["MiddlewareServicesUrls:GetPersonBriefDetails"];
        public string GetRelation => _configuration["MiddlewareServicesUrls:GetRelation"];
        public string GetImage => _configuration["ExternalServicesUrls:GetImage"];
        public string GetUserProfileFromBpm => _configuration["MiddlewareServicesUrls:GetUserProfileFromBpm"];
        public string ReadImage => _configuration["MiddlewareServicesUrls:ReadImage"];
        public string ReadImageERP => _configuration["MiddlewareServicesUrls:ReadImageERP"];
        public string AccessToken => _configuration["MiddlewareServicesUrls:AccessToken"];
        public string LoanSummary => _configuration["MiddlewareServicesUrls:LoanSummary"];
        public string DeviceInstallmentSummary => _configuration["MiddlewareServicesUrls:DeviceInstallmentSummary"];
        public string LeaveHistory => _configuration["MiddlewareServicesUrls:LeaveHistory"];
        public string GetAddress => _configuration["MiddlewareServicesUrls:GetAddress"];
        public string GetBankAccount => _configuration["MiddlewareServicesUrls:GetBankAccount"];
        public string GetDegrees => _configuration["MiddlewareServicesUrls:GetDegrees"];
        public string GetCities => _configuration["MiddlewareServicesUrls:GetCities"];
        public string GetMajors => _configuration["MiddlewareServicesUrls:GetMajors"];
        public string GetPhones => _configuration["MiddlewareServicesUrls:GetPhones"];
        public string GetJobs => _configuration["MiddlewareServicesUrls:GetJobs"];
        public string GetEducations => _configuration["MiddlewareServicesUrls:GetEducations"];
        public string GetIdentifications => _configuration["MiddlewareServicesUrls:GetIdentifications"];
        public string SendSMS_Url => _configuration["MiddlewareServicesUrls:SMS_Url"];
        public string SendEMail_Url => _configuration["MiddlewareServicesUrls:EMail_Url"];
        public string FlexAllowance => _configuration["MiddlewareServicesUrls:FlexAllowance"];
        public string GetNotificationTemplate => _configuration["MiddlewareServicesUrls:NotificationTemplateUrl"];
        public string PaySlip => _configuration["MiddlewareServicesUrls:PaySlip"];
        public string Attendance => _configuration["MiddlewareServicesUrls:Attendance"];
        public string Shortage => _configuration["MiddlewareServicesUrls:Shortage"];
        public string GetProfileFromADUrl => _configuration["MiddlewareServicesUrls:GetProfileFromADUrl"];
        public string GetEmpDetails => _configuration["MiddlewareServicesUrls:GetEmpDetails"];
        public string GetFullEmpDetails => _configuration["MiddlewareServicesUrls:GetFullEmpDetails"];
        public string GetCostCenter => _configuration["MiddlewareServicesUrls:GetCostCenter"];
        public string CheckEligibility => _configuration["MiddlewareServicesUrls:CheckEligibility"];
        public string GetRelative => _configuration["MiddlewareServicesUrls:GetRelative"];
        public string GetSkills => _configuration["MiddlewareServicesUrls:GetSkills"];
        public string GetTrainings => _configuration["MiddlewareServicesUrls:GetTrainings"];
        public string BpmCheckInOut => _configuration["MiddlewareServicesUrls:CheckInOut"];
        public string GetBusinessArea => _configuration["MiddlewareServicesUrls:GetBusinessArea"];
        public string GetSubOrdinate => _configuration["MiddlewareServicesUrls:GetSubOrdinate"];
        public string GetAccess => _configuration["MiddlewareServicesUrls:GetAccess"];
        public string GetModule => _configuration["MiddlewareServicesUrls:GetModule"];
        public string GetRole => _configuration["MiddlewareServicesUrls:GetRole"];
        public string GetCommission => _configuration["MiddlewareServicesUrls:GetCommission"];
        public string GetCommissionSummary => _configuration["MiddlewareServicesUrls:GetCommissionSummary"];
        public string GetCountries => _configuration["MiddlewareServicesUrls:GetCountries"];
        public string UploadFileBase64 => _configuration["MiddlewareServicesUrls:UploadFileBase64"];
        public string GetUniversities => _configuration["MiddlewareServicesUrls:GetUniversities"];
        public string GetRequestAttachments => _configuration["MiddlewareServicesUrls:GetRequestAttachments"]; 
        public string GetChannelsgotTalentCompletedRequestsForVoting => _configuration["MiddlewareServicesUrls:GetChannelsgotTalentCompletedRequestsForVoting"]; 
        public string GetEmployeeDailyAttendanceReport => _configuration["MiddlewareServicesUrls:DailyAttendanceReport"];
        public string GetEmployeeAttendancePeriods => _configuration["MiddlewareServicesUrls:GetEmployeeAttendancePeriods"];
        public string GetEmployeeWeeklyAttendanceReport => _configuration["MiddlewareServicesUrls:WeeklyAttendanceReport"];
        public string GetSharikatyDiscountUrl => _configuration["MiddlewareServicesUrls:GetSharikatyDiscountUrl"];
        public string GetSharikatyAccountUrl => _configuration["MiddlewareServicesUrls:GetSharikatyAccountUrl"];
        public string AddSharikatyDiscountUrl => _configuration["MiddlewareServicesUrls:AddSharikatyDiscountUrl"];
        public string DeleteSharikatyDiscountUrl => _configuration["MiddlewareServicesUrls:DeleteSharikatyDiscountUrl"];
        public string GetAssetsUrl => _configuration["MiddlewareServicesUrls:GetAssetsUrl"];
        public string SendSmsUrl => _configuration["MiddlewareServicesUrls:SendSmsUrl"];
        public string GetPersonTransportationAllowance => _configuration["MiddlewareServicesUrls:GetPersonTransportationAllowance"];
        public string GetLanguageLookup => _configuration["MiddlewareServicesUrls:GetLanguageLookup"];
        public string GetAlienInfo => _configuration["MiddlewareServicesUrls:GetAlienInfo"];
        public string GetCitizenInfo => _configuration["MiddlewareServicesUrls:GetCitizenInfo"];
        public string GetAlienEmpInfo => _configuration["MiddlewareServicesUrls:GetAlienEmpInfo"];
        public string GetCitizenEmpInfo => _configuration["MiddlewareServicesUrls:GetCitizenEmpInfo"];
        public string GetAlienEmpDependents => _configuration["MiddlewareServicesUrls:GetAlienEmpDependents"];
        public string GetCitizenEmpDependents => _configuration["MiddlewareServicesUrls:GetCitizenEmpDependents"];
        public string UpdateAssetAssignment => _configuration["MiddlewareServicesUrls:UpdateAssetAssignment"];
        public string BulkApprovalUrl => _configuration["MiddlewareServicesUrls:BulkApprovalUrl"];
    }
}
