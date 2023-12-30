using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.EMS
{
    public interface IEMSService
    {
        Task<ServiceOutput> GetEmployeeInfoById(string id);
        Task<ServiceOutput> GetEmployeeJobInfoById(string id);
        Task<ServiceOutput> GetLocationInfoById(string id);
        Task<ServiceOutput> GetVacancyJobInfoByPositionId(string positionId);
        Task<ServiceOutput> GetCompensationInfoByEmployeeId(string employeeId);
        Task<ServiceOutput> GetEmployeeeVacationInfoById(string id);
        Task<ServiceOutput> GetSectionInfoById(string id);
        Task<ServiceOutput> GetLocations();
        Task<ServiceOutput> GetLegalEntities();
        Task<ServiceOutput> GetSectors(string legalEntityId);
        Task<ServiceOutput> GetGeneralDepartmenets(string sectorId);
        Task<ServiceOutput> GetDepartmenets(string generalDepartmenetId);
        Task<ServiceOutput> GetDivisions(string departmenetId);
        Task<ServiceOutput> GetSections(string divisionId);
        Task<ServiceOutput> GetUnits(string sectionId);
        Task<ServiceOutput> GetRoleMembers(string roleName);
        Task<ServiceOutput> GetUserRole(string userId);
        Task<ServiceOutput> GetUserRoleAdv(string userId, string domain, Language language);
        Task<ServiceOutput> GetUserRoleForSpecialCircumstancesRequest(string userId);
        Task<ServiceOutput> GetGrades();
        Task<ServiceOutput> AddEmployeeMovement(AddEmployeeMovementDto dto);
        Task<ServiceOutput> AddPosition(AddPositionDto dto);
        Task<ServiceOutput> UpdateCompensation(UpdateCompensationDto dto);

        Task<ServiceOutput> GetEductionLevel();
        Task<ServiceOutput> GetVacancyList();
        Task<ServiceOutput> GetLocationList();
        Task<ServiceOutput> GetSectorList();
        Task<ServiceOutput> GetJobTitle();
        Task<ServiceOutput> GetVacancyPostingStatus();
        Task<ServiceOutput> GetVacancySLAStatus();
        Task<ServiceOutput> GetDepartment();
        Task<ServiceOutput> GetPositions();
        Task<ServiceOutput> GetLocation();
        Task<ServiceOutput> GetSectors();
        Task<ServiceOutput> GetUserRoleForLiveDashboard(string userId);
        Task<ServiceOutput> GetNumericalGrades();
        Task<ServiceOutput> GetEmployeesJobTitles();
        Task<ServiceOutput> GetEmployeesByFilter(EmployeeFilter filter, Language languageCode);
        Task<ServiceOutput> UpdateScoreConfiguration(UpdateScoreBody body);
        Task<ServiceOutput> GetEmployeeCareerPathMovement(EmployeeCareerPathMovmentRequest reqModel);
    }
}
