using Microsoft.Extensions.Configuration;


namespace SelfService.Domain.IntegrationUrls
{
    public class ExternalServicesUrls
    {
        private readonly IConfiguration _configuration;
        private readonly string _bpmBaseUrl;
        private readonly string _emsBpmBaseUrl;
        private readonly string _emsSpecialCase;
        private readonly string _emsVacancy;
        private readonly string _emsRotationDashboardSwagger;
        private readonly string _updateScoreConfiguration;
        private readonly string _emsNotExtendRotation;


        public ExternalServicesUrls(IConfiguration configuration)
        {
            _configuration = configuration;
            _bpmBaseUrl = _configuration["ExternalServicesBaseUrls:Bpm"];
            _emsBpmBaseUrl = _configuration["ExternalServicesBaseUrls:EmsBpm"];
            _emsSpecialCase = _configuration["ExternalServicesBaseUrls:EMSSpecialCase"];
            _emsVacancy = _configuration["ExternalServicesBaseUrls:EMSVacancy"];
            _emsRotationDashboardSwagger = _configuration["ExternalServicesBaseUrls:RotationDashboardSwagger"];
            _updateScoreConfiguration = _configuration["ExternalServicesBaseUrls:UpdateScore"];
            _emsNotExtendRotation = _configuration["ExternalServicesBaseUrls:EMSNotExtendRotation"];
        }
        public string BpmInitiateRequestUrl =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:InitiateRequest"];
        public string EMsBpmInitiateRequestUrl =>
          _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:InitiateRequest"];

        public string LogBpmProvisionResponse =>
    _configuration["ExternalServicesEndPoints:Bpm:LogBpmProvisionResponse"];

        public string BpmGetMyTasksUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmGetMyTasks"];
        public string BpmGetDelegatedTasksUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmGetDelegatedTasks"];
        public string BpmPrivateCommentsWhiteListURL => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmPrivateCommentsWhiteList"];

        public string BpmGetMyTotalTasksUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmGetMyTotalTasksUrl"];
        public string BpmGetTasksByRequestUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmGetTasksByRequestUrl"];

        public string BpmDelegateTaskUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmDelegateTask"];

        public string BpmCompleteTaskUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmCompleteTask"];
        public string ValidateTaskOwnerUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:ValidateTaskOwner"];
        public string BpmSuspendResumeTask => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmSuspendResumeTask"];

        public string BpmTerminateProcessUrl => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmTerminateProcess"];

        public string BpmReopenRequestUrl =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmReopenRequest"];

        public string BpmAddComment => _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmAddComment"];

        public string BpmGetTaskAssigneeUrl =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetTaskAssignee"];

        public string EMSGetSectors => _emsSpecialCase + _configuration["ExternalServicesEndPoints:EMS:GetSectors"];
        public string BpmGetTaskListAssigneeUrl =>
    _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetTaskListAssignee"];

        public string EMSWithdrawApplicationUrl => _emsVacancy + _configuration["ExternalServicesEndPoints:EMS:WithdrawApplication"];
        public string EMSRejectApplicationUrl => _emsVacancy + _configuration["ExternalServicesEndPoints:EMS:RejectApplication"];
        public string EMSLatestEmployeeRatingUrl => _emsVacancy + _configuration["ExternalServicesEndPoints:EMS:LatestRating"];
        public string EMSSecondLatestEmployeeRatingUrl => _emsVacancy + _configuration["ExternalServicesEndPoints:EMS:SecondLatestRating"];
        public string BpmGetRoleMembersUrl =>
   _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetRoleMembers"];
        public string GetMainCategoryServicesList =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetMainCategoryServicesList"];
        public string GetRolesPerService =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetRolesPerService"];
        public string GetDepartmentGroupsfromKey =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetDepartmentGroupsfromKey"];

        public string BpmGetUsersRequestsCategorized =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetUsersRequestsCategorized"];
        public string BpmGetAllRequestsStatusesCounts =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetAllRequestsStatusesCounts"];
        public string BpmGetMyTeamRequestsWithStatus =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetMyTeamRequestsWithStatus"];
        public string BpmsubCategoryChart =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:subCategoryChart"];
        public string BpmrequestPerStatus =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:requestPerStatus"];
        public string BpmMainServiceSummary =>
            _bpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:BpmMainServiceSummary"];
        public string EmsBpmGetHolidays =>
    _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:EMS:GetHolidays"];

        public string GetBpmCandidatesFillingVacancy =>
    _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetBpmCandidatesFillingVacancy"];
        public string GetBpmCandidatesFillingVacancyByEmpIds =>
   _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:Bpm:GetBpmCandidatesFillingVacancyByEmpIds"];
        public string EmsGetEmployeesJobTitlesUrl => _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:EMS:GetEmployeesJobTitles"];
        public string EmsGetEmployeesByFilter => _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:EMS:GetEmployeesByFilter"];

        public string EMSRotationDashboardSwaggerUrl => _emsRotationDashboardSwagger + _configuration["ExternalServicesEndPoints:EMS:rotationDashboardServices"];
        public string UpdateSocreUrl => _updateScoreConfiguration + _configuration["ExternalServicesEndPoints:EMS:UpdateScore"];
        public string EMSDynamicRolesVacancyDashboard => _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:EMS:EMSDynamicRoleVacancyDashboard"];
        public string ExchangeServerBaseUrl =>   _configuration["ExchangeServer:BaseUrl"];
        public string ExchangeServerUserName =>   _configuration["ExchangeServer:UserName"];
        public string ExchangeServerPassword =>   _configuration["ExchangeServer:Password"];
        public string ExchangeServerDomain => _configuration["ExchangeServer:Domain"];
        public string ConfigurationSLAForProcess => "http://10.55.72.82:5555" + _configuration["ExternalServicesEndPoints:EMS:configureSLAForProcess"];
        public string RotationEnginePlanPreparation => _configuration["ExternalServicesEndPoints:EMS:RotationEnginePlanPreparation"];
        public string NotExtendRotation => _emsNotExtendRotation + _configuration["ExternalServicesEndPoints:EMS:NotExtendRotation"];
        public string EmpCareerPath => _emsBpmBaseUrl + _configuration["ExternalServicesEndPoints:EMS:EmpCareerPathURL"];
    }
}
