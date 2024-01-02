using SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.EMSRepository
{
    public interface IEMSRepository
    {
        Task<EmployeeInfo> GetEmployeeInfoById(string id);
        Task<LocationInfo> GetLocationInfoById(string id);
        Task<VacancyJobInfo> GetJobInfoByPositionId(string positionId);
        Task<CompensationInfo> GetCompensationInfoByEmployeeId(string employeeId);
        Task<EmployeeVacationInfo> GetEmployeeeVacationInfoById(string id);
        Task<SectionInfo> GetSectionInfoById(string id);
        Task<List<Lookup>> GetLocations();
        Task<List<Lookup>> GetLegalEntities();
        Task<List<Lookup>> GetSectorsByLegalEntityId(string legalEntityId);// Sector / Deputyship
        Task<List<Lookup>> GetGeneralDepartmenetsBySectorId(string sectorId);
        Task<List<Lookup>> GetDepartmentsByGeneralDepartmenetId(string generalDepartmenetId);
        Task<List<Lookup>> GetDivisionsByDepartmentId(string departmentId);
        Task<List<Lookup>> GetSectionsByDivisionId(string divisionId);
        Task<List<Lookup>> GetUnitsBySectionId(string sectionId);
        Task<List<string>> GetRoleMembers(string roleName);
        Task<List<string>> GetGrades();
        Task<Status> AddEmployeeMovement(AddEmployeeMovementDto dto);
        Task<AddPositionResponse> AddPosition(AddPositionDto dto);
        Task<Status> UpdateCompensation(UpdateCompensationDto dto);
        Task<List<JobVacanciesResponse>> getJobVacancies();
        Task<List<EmployeeProfileResponse>>  getEmployeeProfile();
        Task<bool> WithdrawRequest(TerminateProcessBody terminateProcessBody, string requestOrder, string businessServiceName);
        Task<bool> RejectJobApplication(RejectJobApplicationBody rejectJobApplicationBody);
        Task<EmployeeLatestRatingResponse> GetLatestEmployeeRating(string employeeId);
        Task<EmployeeSecondLatestRatingResponse> GetSecondLatestRating(string employeeId);
        Task<EmployeesJobTitleResponse> GetEmployeesJobTitles();
        Task<GetEmployeesByFilteResponse> GetEmployeesByFilter(EmployeeFilter filter);
        Task<RotationSpecialDashboardResponse> GetRotationSpecialDashboard();
        Task<UpdateScoreResponse> UpdateScoreEngine(UpdateScoreBody body);
        Task<EMSDynamicRolesVacancyDashboardResponse> EMSDynamicRolesVacancyDashboard(string empId);
        Task<ConfigureSLAForProcessResponse> ConfigurationSLAForProcess(ConfigureSLAForProcessBody req);
        Task<object> EMSNotExtendRotation(EMSSendTenureEndingMobilityTeamNotification req);
        Task<string> RotationEnginePlanPerparation(RotationPlanDto req);
        Task<EmployeeCareerPathMovmentBPMRespone> GetEmployeeCareerPathMovement(EmployeeCareerPathMovmentRequest reqModel);
    }
}
