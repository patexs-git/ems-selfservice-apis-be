using AutoMapper;
using MoreLinq;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using SelfService.Services.Services.UserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.Services.EMS
{
    public class EMSService : ServiceResponse, IEMSService
    {
        private readonly IEMSRepository _emsRepository;
        private readonly IAdminDashboardRequestRepository _adminDashboardRequestRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IUserCacheService _userCacheService;

        public EMSService(IEMSRepository emsRepository, IAdminDashboardRequestRepository adminDashboardRequestRepository, IMapper mapper, IUnitOfWork uow,
            IUserCacheService userCacheService)
        {
            _emsRepository = emsRepository;
            _adminDashboardRequestRepository = adminDashboardRequestRepository;
            _mapper = mapper;
            _uow = uow;
            _jobVacancyRepository = _uow.GetRepository<IJobVacancyRepository>();
            _userCacheService = userCacheService;
        }

        public async Task<ServiceOutput> GetEmployeeInfoById(string id)
        {
            var employeeInfo = await _emsRepository.GetEmployeeInfoById(id);
            if (employeeInfo == null)
                return GetResponse(null, null, false);
            var data = _mapper.Map<EmployeeInfo, GetEmployeeInfoDto>(employeeInfo);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetEmployeeJobInfoById(string id)
        {
            var data = new EmployeeJobInfoResponse();
            data.EmployeeInfo = await _emsRepository.GetEmployeeInfoById(id);

            if (data.EmployeeInfo == null)
                return GetResponse(null, null, false);

            data.VacancyJobInfo = await _emsRepository.GetJobInfoByPositionId(data.EmployeeInfo.PositionId);
            data.SecondLastRating = await _emsRepository.GetSecondLatestRating(id);
            data.LatestEmployeeRating = await _emsRepository.GetLatestEmployeeRating(id);

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetLocationInfoById(string id)
        {
            var locationInfo = await _emsRepository.GetLocationInfoById(id);
            if (locationInfo == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<LocationInfo, GetLocationInfoDto>(locationInfo);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetVacancyJobInfoByPositionId(string positionId)
        {
            var vacancyJobInfo = await _emsRepository.GetJobInfoByPositionId(positionId);
            if (vacancyJobInfo == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<VacancyJobInfo, GetVacancyJobInfoDto>(vacancyJobInfo);

            if (data.Vacant is null)
                throw new YouxelException("Vacant for job code not have value");
            else if (data.Vacant == false)
                return GetResponse(data, "ERR_EMS_Internal_48", false);
            else
            {
                var specialCircTrnsferRequest = await _adminDashboardRequestRepository.GetAsync(r =>
                    r.VacantPositionId == vacancyJobInfo.PositionId && r.Request.IsCompleted != true, r => r.Request);
                if (specialCircTrnsferRequest != null)
                {
                    data.IsPositionIdUsed = true;
                    data.RequestOrderUsePositionId = specialCircTrnsferRequest.RequestOrder;
                    return GetResponse(data, "ERR_EMS_Internal_49", false);
                }
                return GetResponse(data);
            }
        }

        public async Task<ServiceOutput> GetCompensationInfoByEmployeeId(string employeeId)
        {
            var compensationInfo = await _emsRepository.GetCompensationInfoByEmployeeId(employeeId);
            if (compensationInfo == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<CompensationInfo, GetCompensationInfoDto>(compensationInfo);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetEmployeeeVacationInfoById(string id)
        {
            var employeeeVacationInfo = await _emsRepository.GetEmployeeeVacationInfoById(id);
            if (employeeeVacationInfo == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<EmployeeVacationInfo, GetEmployeeeVacationInfoDto>(employeeeVacationInfo);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetSectionInfoById(string id)
        {
            var sectionInfo = await _emsRepository.GetSectionInfoById(id);
            if (sectionInfo == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<SectionInfo, GetSectionInfoDto>(sectionInfo);
            return GetResponse(data);
        }



        #region Lookups
        public async Task<ServiceOutput> GetLocations()
        {
            var lookupData = await _emsRepository.GetLocations();
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetLegalEntities()
        {
            var lookupData = await _emsRepository.GetLegalEntities();
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetSectors(string legalEntityId)
        {
            var lookupData = await _emsRepository.GetSectorsByLegalEntityId(legalEntityId);
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetGeneralDepartmenets(string sectorId)
        {
            var lookupData = await _emsRepository.GetGeneralDepartmenetsBySectorId(sectorId);
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetDepartmenets(string generalDepartmenetId)
        {
            var lookupData = await _emsRepository.GetDepartmentsByGeneralDepartmenetId(generalDepartmenetId);
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetDivisions(string departmenetId)
        {
            var lookupData = await _emsRepository.GetDivisionsByDepartmentId(departmenetId);
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetSections(string divisionId)
        {
            var lookupData = await _emsRepository.GetSectionsByDivisionId(divisionId);
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetUnits(string sectionId)
        {
            var lookupData = await _emsRepository.GetUnitsBySectionId(sectionId);
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetRoleMembers(string roleName)
        {
            var lookupData = await _emsRepository.GetRoleMembers(roleName);
            if (lookupData == null)
                return GetResponse(null, null, false);

            return GetResponse(lookupData);
        }
        public async Task<ServiceOutput> GetUserRole(string userId)
        {
            var roles = new List<string>()
            {
                PendingOn.EMSMobilityTeam, 
                //PendingOn.EMSMedicalInsurance,
                PendingOn.EMSHRBusinessPartner,
                //PendingOn.EMSCompensation,
                PendingOn.Governor,
                PendingOn.EMSSpecialCircumstancesGroup,
                PendingOn.EMSGMTalentManagementAndPerformance,
                PendingOn.EMSDeputyGovernorHR
            };
            foreach (var role in roles)
            {
                var roleMembers = await _emsRepository.GetRoleMembers(role);
                if (roleMembers != null && roleMembers.Count() > 0 && roleMembers.Contains(userId))
                    return GetResponse(role);
            }
            return GetResponse(null, null, false);
        }

        public async Task<ServiceOutput> GetUserRoleAdv(string userId, string domain, Language language)
        {
            var roles = new List<string>()
            {
                PendingOn.EMSMobilityTeam, 
                //PendingOn.EMSMedicalInsurance,
                PendingOn.EMSHRBusinessPartner,
                //PendingOn.EMSCompensation,
                PendingOn.Governor,
                PendingOn.EMSGoverner,
                PendingOn.EMSSpecialCircumstancesGroup,
                PendingOn.EMSGMTalentManagementAndPerformance,
                PendingOn.EMSDeputyGovernorHR,
                PendingOn.EMSHRAdmin,
                PendingOn.HRBPTeam,
                PendingOn.Recruiter,
                PendingOn.ZatcaAcademy,
                PendingOn.SecurityUnit,
                PendingOn.EMSCompensation,
                PendingOn.EMSMobilityDirector,
                PendingOn.EMSCompensationTeamManager
            };

            var assignedUserRoles = new List<string>();
            foreach (var role in roles)
            {
                var roleMembers = await _emsRepository.GetRoleMembers(role);
                if (roleMembers != null && roleMembers.Count() > 0 && roleMembers.Contains(userId))
                    assignedUserRoles.Add(role);
                //if (roleMembers != null && roleMembers.Count() > 0 && roleMembers.Contains(userId))
                //    return GetResponse(role);
            }

            var emp = await _userCacheService.RestoreUserFromCache(userId + domain, language);

            var dynamicRoles = await _emsRepository.EMSDynamicRolesVacancyDashboard(emp.EmployeeId);
            if (dynamicRoles != null && dynamicRoles.Status != null && !dynamicRoles.Status.Equals("1"))
            {
                switch (dynamicRoles.UserLevel)
                {
                    case "1":
                        assignedUserRoles.Add(PendingOn.DeputyGovernorOfHiringManager);
                        break;
                    case "2":
                        assignedUserRoles.Add(PendingOn.GMOfHiringManager);
                        break;
                    case "3":
                        assignedUserRoles.Add(PendingOn.HiringManager);
                        break;
                }
            }

            return GetResponse(assignedUserRoles);//always success - in case of fialure the list will be empty
        }

        public async Task<ServiceOutput> GetUserRoleForSpecialCircumstancesRequest(string userId)
        {
            var roles = new List<string>()
            {
                PendingOn.EMSMobilityTeam,
                PendingOn.EMSMedicalInsurance,
                PendingOn.Governor,
                PendingOn.EMSHRBusinessPartner,
                PendingOn.EMSSpecialCircumstancesGroup,
                PendingOn.EMSCompensation,
                PendingOn.EMSPayroll,
                PendingOn.EMSMobilityDirector,
                PendingOn.EMSGMTalentManagementAndPerformance,
                PendingOn.EMSDeputyGovernorHR,
            };
            foreach (var role in roles)
            {
                var roleMembers = await _emsRepository.GetRoleMembers(role);
                if (roleMembers != null && roleMembers.Count() > 0 && roleMembers.Contains(userId))
                    return GetResponse(role);
            }
            return GetResponse(null, null, false);
        }
        public async Task<ServiceOutput> GetGrades()
        {
            var lookupData = await _emsRepository.GetGrades();
            if (lookupData == null)
                return GetResponse(null, null, false);

            return GetResponse(lookupData);
        }
        public async Task<ServiceOutput> GetNumericalGrades()
        {
            var data = await _emsRepository.GetGrades();
            if (data == null)
                return GetResponse(null, null, false);
            List<int> lookupData = new List<int>();

            foreach (string number in data)
            {
                if (Int32.TryParse(number, out int value))
                {
                    lookupData.Add(value);
                }
            }

            return GetResponse(lookupData?.OrderBy(x => x));
        }
        #endregion
        public async Task<ServiceOutput> AddEmployeeMovement(AddEmployeeMovementDto dto)
        {
            var result = await _emsRepository.AddEmployeeMovement(dto);
            if (result == null)
                return GetResponse(null, null, false);

            return GetResponse(result);
        }
        public async Task<ServiceOutput> AddPosition(AddPositionDto dto)
        {
            var result = await _emsRepository.AddPosition(dto);
            if (result == null)
                return GetResponse(null, null, false);

            return GetResponse(result);
        }
        public async Task<ServiceOutput> UpdateCompensation(UpdateCompensationDto dto)
        {
            var result = await _emsRepository.UpdateCompensation(dto);
            if (result == null)
                return GetResponse(null, null, false);

            return GetResponse(result);
        }


        public async Task<ServiceOutput> GetEductionLevel()
        {
            // var lookupData = await _emsRepository.GetSectionsByDivisionId(divisionId);
            var lookupData = new List<Lookup>();
            lookupData.Add(new Lookup() { Id = "1", NameAr = "درجة الماجستير", NameEn = "Master", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "2", NameAr = "ثانوي", NameEn = "Secondary", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "3", NameAr = "بكالوريس", NameEn = "Bachelor's", CostCenterId = "" });
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetVacancyList()
        {
            var lookupData = new List<Lookup>();
            lookupData.Add(new Lookup() { Id = "1", NameAr = "تكنولوجيا المعلومات", NameEn = "IT Support", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "2", NameAr = "الموارد البشرية", NameEn = "HR BP", CostCenterId = "" });
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetLocationList()
        {
            var lookupData = new List<Lookup>();
            lookupData.Add(new Lookup() { Id = "1", NameAr = "الرياض", NameEn = "Riyadh", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "2", NameAr = "أبها", NameEn = "Abha", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "3", NameAr = "جدة", NameEn = "Jeddeh", CostCenterId = "" });
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetSectorList()
        {
            var lookupData = new List<Lookup>();
            lookupData.Add(new Lookup() { Id = "1", NameAr = "تجربة1", NameEn = "Test1", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "2", NameAr = "تجربة2", NameEn = "Test2", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "3", NameAr = "تجربة3", NameEn = "Test3", CostCenterId = "" });
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetJobTitle()
        {
            var jobTitleLst = _jobVacancyRepository.GetAll().DistinctBy(x => x.Code).ToList();

            var data = _mapper.Map<List<JobVacancy>, List<JobTitleDto>>(jobTitleLst);

            if (jobTitleLst == null)
                return GetResponse(null, null, false);

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetDepartment()
        {

            var deptLst = _jobVacancyRepository.GetAll().Where(x => x.DepartmentCode != null).DistinctBy(x => x.DepartmentCode).ToList();

            var data = _mapper.Map<List<JobVacancy>, List<DepartmentDto>>(deptLst);

            if (deptLst == null)
                return GetResponse(null, null, false);


            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetVacancyPostingStatus()
        {
            var lookupData = new List<Lookup>();
            lookupData.Add(new Lookup() { Id = "1", NameAr = "أول مرة", NameEn = "First Time", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "2", NameAr = "مكررة", NameEn = "Repeated", CostCenterId = "" });
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetVacancySLAStatus()
        {
            var lookupData = new List<Lookup>();
            lookupData.Add(new Lookup() { Id = "1", NameAr = "قيد التنفيذ", NameEn = "On Scsedule", CostCenterId = "" });
            lookupData.Add(new Lookup() { Id = "2", NameAr = "متأخرة", NameEn = "Late", CostCenterId = "" });
            if (lookupData == null)
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetLookupDto>>(lookupData);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetPositions()
        {
            var positionLst = _jobVacancyRepository.GetAll().DistinctBy(x => x.Code).ToList();

            var data = _mapper.Map<List<JobVacancy>, List<PositionDto>>(positionLst);

            if (positionLst == null)
                return GetResponse(null, null, false);

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetLocation()
        {
            var loctionLst = _jobVacancyRepository.GetAll().Where(x => x.LocationCode != null).DistinctBy(x => x.LocationCode).ToList();

            var data = _mapper.Map<List<JobVacancy>, List<LocationDto>>(loctionLst);

            if (loctionLst == null)
                return GetResponse(null, null, false);

            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetSectors()
        {
            var sectorLst = _jobVacancyRepository.GetAll().Where(x => x.SectorCode != null).DistinctBy(x => x.SectorCode).ToList();

            var data = _mapper.Map<List<JobVacancy>, List<SectorDto>>(sectorLst);

            if (sectorLst == null)
                return GetResponse(null, null, false);

            return GetResponse(data);
        }
        //#endregion
        public async Task<ServiceOutput> GetUserRoleForLiveDashboard(string userId)
        {
            try
            {
                var roles = new List<string>()
            {
                PendingOnVacancyLiveDashboard.Recruiter,
                PendingOnVacancyLiveDashboard.ZatcaAcademy,
                PendingOnVacancyLiveDashboard.SecurityUnit,
                PendingOnVacancyLiveDashboard.EMSCompensation,
                PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance,
                PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR,

                PendingOnVacancyLiveDashboard.HiringManager,
                PendingOnVacancyLiveDashboard.HRBP,
                PendingOnVacancyLiveDashboard.GMOfHiringManager,
                PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager,
                PendingOnVacancyLiveDashboard.EMSCompensationTeamManager,
                PendingOnVacancyLiveDashboard.Governor
            };
                foreach (var role in roles)
                {
                    var roleMembers = await _emsRepository.GetRoleMembers(role);
                    if (roleMembers != null && roleMembers.Count() > 0 && roleMembers.Contains(userId))
                        return GetResponse(role);
                }
                return GetResponse(null, "ERR_EMS_51", false);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_55", false);
            }

        }

        public async Task<ServiceOutput> GetEmployeesJobTitles()
        {
            var response = await _emsRepository.GetEmployeesJobTitles();
            if (response == null && !response.EmployeesJobTitles.Any())
                return GetResponse(null, null, false);
            var data = _mapper.Map<List<GetLookupDto>>(response.EmployeesJobTitles);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetEmployeesByFilter(EmployeeFilter filter, Language languageCode)
        {
            if (string.IsNullOrWhiteSpace(filter.SectorCode) && string.IsNullOrWhiteSpace(filter.LocationCode) && string.IsNullOrWhiteSpace(filter.JobTitleCode))
                throw new YouxelException("at least job title, sector or location is mandatory");

            var response = await _emsRepository.GetEmployeesByFilter(filter);
            if (response == null && !response.Employees.Any())
                return GetResponse(null, null, false);

            var data = _mapper.Map<List<GetEmployeeByFilterResponseDto>>(response.Employees);

            if (!string.IsNullOrWhiteSpace(filter.Name))
                data = languageCode == Language.En ? data.Where(e => e.FullNameEn.Contains(filter.Name)).ToList() : data.Where(e => e.FullNameAr.Contains(filter.Name)).ToList();

            return GetResponse(data);
        }

        public async Task<ServiceOutput> UpdateScoreConfiguration(UpdateScoreBody body)
        {
            var response = await _emsRepository.UpdateScoreEngine(body);

            if (response == null)
                return GetResponse(null, "ERR_EMS_51", false);

            return GetResponse(response);
        }

        public async Task<ServiceOutput> GetEmployeeCareerPathMovement(EmployeeCareerPathMovmentRequest reqModel)
        {
            try
            {
                var empCareerPath = await _emsRepository.GetEmployeeCareerPathMovement(reqModel);

                //var comp = new List<BaseCareerPathMovementJobCompetency>();
                //comp.Add(new BaseCareerPathMovementJobCompetency
                //{
                //    Code = "c1",
                //    CompNameAr = "c1 name ar",
                //    CompNameEn = "c1 name en"
                //});
                //comp.Add(new BaseCareerPathMovementJobCompetency
                //{
                //    Code = "c2",
                //    CompNameAr = "c2 name ar",
                //    CompNameEn = "c2 name en"
                //});

                //var empCareerPath = new EmployeeCareerPathMovmentBPMRespone()
                //{
                //    BPMResponse = new EmployeeCareerPathMovmentResponse() {
                //        EmployeeJobInfo = new EmployeeCareerPathEmpJobInfo()
                //        {
                //            JobFamilyNameEn = "job fam",
                //            JobFamilyNameAr = "وظيفة ع",
                //            JobGrade = "30",
                //            JobId = "12344",
                //            JobNameAr = "وظيفة",
                //            JobNameEn = "job"
                //        },
                //        CareerPathVerticalMovment = new List<EmployeeCareerPathVerticalMovement>(),
                //        CareerPathHorizontalMovment = new List<EmployeeCareerPathHorizontalMovement>(),
                //        CareerPathWideRangeMovment = new List<EmployeeCareerPathWideRangeMovement>()
                //    }
                //};

                //empCareerPath.BPMResponse.CareerPathVerticalMovment.Add(new EmployeeCareerPathVerticalMovement
                //{
                //    JobFamilyNameEn = "v job fam",
                //    JobFamilyNameAr = "وظيفة ع",
                //    JobGrade = "30",
                //    JobId = "12344",
                //    JobNameAr = "وظيفة",
                //    JobNameEn = "v job",
                //    Competencies = comp
                //});

                //empCareerPath.BPMResponse.CareerPathHorizontalMovment.Add(new EmployeeCareerPathHorizontalMovement

                //{
                //    JobFamilyNameEn = "h job fam",
                //    JobFamilyNameAr = "وظيفة ع",
                //    JobGrade = "30",
                //    JobId = "12344",
                //    JobNameAr = "وظيفة",
                //    JobNameEn = "h job",
                //    Competencies = comp
                //});

                //empCareerPath.BPMResponse.CareerPathWideRangeMovment.Add(new EmployeeCareerPathWideRangeMovement
                //{
                //    JobFamilyNameEn = "w job fam",
                //    JobFamilyNameAr = "وظيفة ع",
                //    JobGrade = "30",
                //    JobId = "12344",
                //    JobNameAr = "وظيفة",
                //    JobNameEn = "w job",
                //    Competencies = comp
                //});

                //if (empCareerPath == null)
                //    return GetResponse(null, "EMS_ERR_INT_BPM_CAREERPATH", false);
                //var data = _mapper.Map<EmployeeCareerPathMovmentResponse, GetEmployeeInfoDto>(empCareerPath);
                
                if (empCareerPath == null)
                    return GetResponse(null, "EMS_ERR_INT_BPM_CAREERPATH", false);
                return GetResponse(empCareerPath);
            }
            catch(Exception ex)
            {
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }
    }
}