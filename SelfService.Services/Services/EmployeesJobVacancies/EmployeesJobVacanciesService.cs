using AutoMapper;
using Microsoft.Extensions.Configuration;
using Youxel.EntityFramework;
using Newtonsoft.Json;
using Youxel.BaseServices;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using System.Linq;
using System;
using SelfService.Integration.Repositories.NotificationRepository;
using Youxel.BaseServices.Models;
using SelfService.Domain.DTO.SmartMatchDailyNotificationsDto;
using System.Collections.Generic;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using System.Threading.Tasks;
using MoreLinq;
using SelfService.Domain.DTO.JobInternal;
using SelfService.Domain.DTO.JobVacancy;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace SelfService.Services.Services.EmployeesJobVacancies
{
    public class EmployeesJobVacanciesService : ServiceResponse, IEmployeesJobVacanciesService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IEmployeesJobVacanciesRepository _empJobVacanciesRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly string _jobeUrl;
        private readonly ISmartMatchDailyNotificationRepository _smartMatchDailyNotificationRepository;
        private readonly ISmartMatchNotificationHistoryRepository _smartMatchNotificationHistoryRepository;
        private readonly IMapper _mapper;
        private readonly INotificationRepository _notificationRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        //private readonly ILogger _logger;
        public EmployeesJobVacanciesService(
            IJobVacancyRepository jobVacancyRepository,
            IEmployeesJobVacanciesRepository empJobVacanciesRepository,
            IUnitOfWork unitOfWork, IConfiguration configuration,
            ISmartMatchDailyNotificationRepository smartMatchDailyNotificationRepository,
            ISmartMatchNotificationHistoryRepository smartMatchNotificationHistoryRepository, IMapper mapper,
            INotificationRepository notificationRepository, IEmployeeProfileRepository employeeProfileRepository
            /*,ILogger logger*/)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _empJobVacanciesRepository = empJobVacanciesRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _jobeUrl = _configuration["SmartMatchNotificate:JobeUrl"];
            _smartMatchDailyNotificationRepository = smartMatchDailyNotificationRepository;
            _smartMatchNotificationHistoryRepository = smartMatchNotificationHistoryRepository;
            _mapper = mapper;
            _notificationRepository = notificationRepository;
            _employeeProfileRepository = employeeProfileRepository;
            //_logger = logger;
        }
        public async System.Threading.Tasks.Task<ServiceOutput> MatchJobForeachEmp(string jobCode)
        {
            try
            {
                JobVacanciesAndSmartMatchSetingDto jobVacancy = _jobVacancyRepository.GetJobVacancy((int)Domain.Enum.Status.InProgress, jobCode);
                if (jobVacancy == null)
                {
                    return GetResponse(null, "ERR_EMS_55", false);
                }
                var empData = _employeeProfileRepository.GetAll().ToList();
                var jobExisted = _empJobVacanciesRepository.GetAll(x => x.JobVacancycode == jobCode).ToList();
                var empIdExistedforJob = empData.Select(a => a.Id).Intersect(jobExisted.Select(b => b.EmployeeId));
                var empExistedforJob = empData.Where(p => empIdExistedforJob.Contains(p.Id)).ToList();
                var newEmpforJob = empData.Where(p => !empIdExistedforJob.Contains(p.Id)).ToList();
                if (jobExisted.Count > 0) {
                    UpdateEmpForJob(empExistedforJob, jobExisted, jobVacancy);
                    if (newEmpforJob.Count() > 0)
                        AddEmpForJob(newEmpforJob, jobVacancy);
                }
                else
                {
                    AddEmpForJob(empData, jobVacancy);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }
        public async System.Threading.Tasks.Task<ServiceOutput> MatchEmpForeachJob(string empCode)
        {
            try
            {
                List<JobVacanciesAndSmartMatchSetingDto> jobVacancies = _jobVacancyRepository.GetJobVacancies((int)Domain.Enum.Status.InProgress);
                var empData = _employeeProfileRepository.GetAll(x => x.EmployeeCode == empCode).FirstOrDefault();
                if (jobVacancies.Count() == 0)
                {
                    return GetResponse(null, "ERR_EMS_55", false);
                }
                if (jobVacancies == null)
                {
                    return GetResponse(null, "ERR_EMS_56", false);
                }
                var jobForEmpExisted = _empJobVacanciesRepository.GetAll(x => x.EmployeeCode == empCode).ToList();
                var jobIdForEmpExisted = jobVacancies.Select(a => a.Id).Intersect(jobForEmpExisted.Select(b => b.JobVacancyId));
                var empExistedforJob = jobVacancies.Where(p => jobIdForEmpExisted.Contains(p.Id)).ToList();
                var newEmpforJob = jobVacancies.Except(empExistedforJob).ToList();
                if (empExistedforJob.Count > 0)
                {
                    //UpdateEmpForJob(empExistedforJob, jobExisted, jobVacancy);
                    //AddEmpForJob(newEmpforJob, jobVacancy);
                    UpdateJobForEmp(empData, jobForEmpExisted, jobVacancies);
                    if (newEmpforJob.Count() > 0)
                        AddJobForEmp(empData, newEmpforJob);
                }
                else
                {
                    AddJobForEmp(empData, jobVacancies);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }
        #region Private Method
        private bool IsMatchEmpForJob(SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy)
        {
           // bool isYear = true, isEducate = true, isJobFamily = true, isCompatancy = true;

            var result =
                (
                    (smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false ||
                        (smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true &&
                        smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId != null && 
                        smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId != null && 
                        smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId)
                    )
                        
                    && (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false ||
                    (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true &&
                    IsMatchYearsOfExperience(smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience, smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel))
                    )
                    
                    && (smartMatchEmpJobVacancy.SmartMatchSeting.Competency == false ||
                    (smartMatchEmpJobVacancy.SmartMatchSeting.Competency == true &&
                    IsMatchCompetency(smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Competency, smartMatchEmpJobVacancy.JobInfoForSmatMatch.Competency, smartMatchEmpJobVacancy.SmartMatchSeting.NumOfCompetencyForMatching))
                    )
                        
                    && (smartMatchEmpJobVacancy.SmartMatchSeting.Education == false ||
                    (smartMatchEmpJobVacancy.SmartMatchSeting.Education == true &&
                    IsMatchEducation(smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels, smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel))
                    )
                );

            //if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true)
            //{
            //    isYear = (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience);
            //}

            //if (smartMatchEmpJobVacancy.SmartMatchSeting.Education == true)
            //{
            //    isEducate = (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => Convert.ToInt16(x.EducationInfo.EducationCode) <= 9));
            //}

            //if (smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
            //{
            //    isJobFamily = (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
            //}

            //if (smartMatchEmpJobVacancy.SmartMatchSeting.Competency == true)
            //{
            //    isCompatancy = IsMatchCompatncyMaturty(smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Competency, smartMatchEmpJobVacancy.JobInfoForSmatMatch.Competency, smartMatchEmpJobVacancy.SmartMatchSeting.CompetencyMatchPercentage, smartMatchEmpJobVacancy.SmartMatchSeting.NumOfCompetencyForMatching);
            //}

            //if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false && smartMatchEmpJobVacancy.SmartMatchSeting.Education == false && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
            //}
            //else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x=>x.Degree.Id ==smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id));
            //}
            //else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id)) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
            //}
            //else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == false && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience);
            //}
            //else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == false && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
            //}
            //else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id)) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience);
            //}
            //else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
            //{
            //    return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id)) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
            //}

            // return isYear && isEducate && isJobFamily && isCompatancy;
            return result;
        }
        private bool IsMatchYearsOfExperience(decimal empExperience, List<EducationAndExperience> jobInfo)
        {
            return jobInfo.Any(x => x.YearsOfExperience <= empExperience);
        }
        private bool IsMatchCompetency(List<CompetencyDto> empCompetency, List<CompetencyDto> vacancyCompetency, int NumOfCompetencyForMatching)
        {
            if (empCompetency.Count() <= 0 || empCompetency == null || vacancyCompetency.Count() <= 0 || vacancyCompetency == null)
            {
                return false;
            }
            return vacancyCompetency.Select(x => x.Code).Intersect(empCompetency.Select(b => b.Code)).ToList().Count() >= NumOfCompetencyForMatching;
        }
        private bool IsMatchEducation(Educations empEducations, List<EducationAndExperience> vacancyEducations)
        {
            if (empEducations == null || vacancyEducations.Count() <= 0 || vacancyEducations == null)
            {
                return false;
            }
            try
            {
                var codes = vacancyEducations.Select(x => Convert.ToInt32(x.EducationInfo.EducationCode)).ToList();
            }
            catch (Exception ex)
            {
                //_logger.LogError("EMS Log Error Smart Match : Educations Code of Job Vacancy");
                return false;
            }
            return vacancyEducations.Any(x => Convert.ToInt16(x.EducationInfo.EducationCode) >= Convert.ToInt16(empEducations.Degree.Id));
        }
        private bool IsMatchCompatncyMaturty(List<CompetencyDto> empComp, List<CompetencyDto> joCompb, float CompetencyMatchPercentage, int NumOfCompetencyForMatching)
        {
            //var joCompbIds = joCompb.Select(x => x.Code).ToList();
            //var jobEmpCompetencyLst = empComp.Where(p => joCompbIds.Contains(p.Code)).ToList();
            
            var jobEmpCompetencyLst = joCompb.Select(a => a.Code).Intersect(empComp.Select(b => b.Code)).ToList();

            return jobEmpCompetencyLst.Count >= NumOfCompetencyForMatching;
        }
        private void SmartMatchDailyNotificationDetaPreparing(EmployeeProfile empObj, JobVacanciesAndSmartMatchSetingDto jobObj, List<SmartMatchNotificationDto> smartMatchDailyNotificationLst)
        {
            // Details Model
            SmartMatchDailyNotificationDetailsDto smartMatchDataNotificateData = new SmartMatchDailyNotificationDetailsDto()
            {
                Education = new EducationDto(),
                Emp = new EmpDto(),
                JobeTitle = new JobeTitleDto(),
                Sectore = new SectoreDto()
            };
            smartMatchDataNotificateData.Education.NameAr = jobObj.EducationNameAR;
            smartMatchDataNotificateData.Education.NameEn = jobObj.EducationNameEN;
            smartMatchDataNotificateData.JobeTitle.NameAr = jobObj.JobTitleAR;
            smartMatchDataNotificateData.JobeTitle.NameEn = jobObj.JobTitleEN;
            smartMatchDataNotificateData.Sectore.NameAr = jobObj.SectorAR;
            smartMatchDataNotificateData.Sectore.NameEn = jobObj.SectorEN;
            smartMatchDataNotificateData.Competency = jobObj.Competency;
            smartMatchDataNotificateData.JobeUrl = _jobeUrl + "/inbox/jobVacanciesDetails/" + jobObj.Id;
            smartMatchDataNotificateData.Emp.NameAr = empObj.EmployeeNameAr;
            smartMatchDataNotificateData.Emp.NameEn = empObj.EmployeeNameEn;
            // obj for SmartMatchDailyNotification
            SmartMatchNotificationDto smartMatchDailyNotification = new SmartMatchNotificationDto();
            smartMatchDailyNotification.JobVacancyId = jobObj.Id;
            smartMatchDailyNotification.EmployeeId = empObj.Id;
            smartMatchDailyNotification.EmployeeEmail = empObj.EmployeeEmail;
            smartMatchDailyNotification.Details = JsonConvert.SerializeObject(smartMatchDataNotificateData);
            smartMatchDailyNotificationLst.Add(smartMatchDailyNotification);
        }
        private void SmartMatchDailyNotificationUpdate(List<SmartMatchNotificationDto> smartMatchDailyNotificationLst)
        {
            List<SmartMatchDailyNotification> smartMatchDailyNotExistedEntities = _smartMatchDailyNotificationRepository.GetAll().ToList();

            if (smartMatchDailyNotExistedEntities.Count > 0)
            {
                _smartMatchDailyNotificationRepository.DeleteRange(smartMatchDailyNotExistedEntities);

                List<SmartMatchNotificationDto> smartMatchDailyNotExistedLst = _mapper.Map<List<SmartMatchDailyNotification>, List<SmartMatchNotificationDto>>(smartMatchDailyNotExistedEntities);
                List<SmartMatchNotificationHistory> smartMatchDailyHistoryEntities = _mapper.Map<List<SmartMatchNotificationDto>, List<SmartMatchNotificationHistory>>(smartMatchDailyNotExistedLst);

                for (int i = 0; i <= smartMatchDailyHistoryEntities.Count; i = i + 100)
                {
                    var InsertSmartMatchDailyHistoryEntitiesLst = smartMatchDailyHistoryEntities.Skip(i).Take(100);
                    _smartMatchNotificationHistoryRepository.AddRange(InsertSmartMatchDailyHistoryEntitiesLst);
                    _unitOfWork.Commit();
                }
            }

            List<SmartMatchDailyNotification> smartMatchDailyNotificationNewLst = _mapper.Map<List<SmartMatchNotificationDto>, List<SmartMatchDailyNotification>>(smartMatchDailyNotificationLst);
            for (int i = 0; i <= smartMatchDailyNotificationNewLst.Count; i = i + 100)
            {
                var InsertSmartMatchDailyNotificationNewLst = smartMatchDailyNotificationNewLst.Skip(i).Take(100);
                _smartMatchDailyNotificationRepository.AddRange(InsertSmartMatchDailyNotificationNewLst);
                _unitOfWork.Commit();
            }
        }

        private void UpdateEmpForJob(List<EmployeeProfile> empLst, List<SelfService.Entities.Entities.EmployeesJobVacancies> empExistedForJobLst, JobVacanciesAndSmartMatchSetingDto jobVacancy) {

            List<SelfService.Entities.Entities.EmployeesJobVacancies> updatExistedEmpVacanciesLst = new List<SelfService.Entities.Entities.EmployeesJobVacancies>();
            List<SmartMatchNotificationDto> smartMatchDailyNotificationLst = new List<SmartMatchNotificationDto>();

            foreach (var empExistedForJobItem in empExistedForJobLst)
            {

                var emp = empLst.Where(x => x.Id == empExistedForJobItem.EmployeeId).FirstOrDefault();
                var item = emp.Educations == null ? null : JsonConvert.DeserializeObject<List<Educations>>(emp.Educations).ToList();
                SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
                {
                    SmartMatchSeting = new SmartMatchSetingDto
                    {
                        Competency = jobVacancy.IsCompetency,
                        CompetencyMatchPercentage = jobVacancy.CompetencyMatchPercentage,
                        NumOfCompetencyForMatching = jobVacancy.NumOfCompetencyForMatching,
                        Education = jobVacancy.Education,
                        JobFamily = jobVacancy.JobFamily,
                        YearsOfExperience = jobVacancy.YearsOfExperience
                    },
                    EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
                    {
                        EducationLevels = emp.Educations == null ? null : JsonConvert.DeserializeObject<Educations>(emp.Educations),
                        JobfamilyId = emp.JobfamilyCode == null ? null : emp.JobfamilyCode,
                        Yearsofexperience = emp.TotalYearsOfExperience,
                        Competency = emp.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(emp.Competency)
                    },
                    JobInfoForSmatMatch = new JobInfoForSmatMatchDto
                    {
                        EducationLevel = jobVacancy.Educations == null ? null : JsonConvert.DeserializeObject<List<EducationAndExperience>>(jobVacancy.Educations),
                        JobfamilyId = jobVacancy.JobfamilyId == null ? null : jobVacancy.JobfamilyId,
                        Yearsofexperience = jobVacancy.Yearsofexperience,
                        Competency = jobVacancy.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(jobVacancy.Competency)
                    }
                };

                SelfService.Entities.Entities.EmployeesJobVacancies updatEmpJobsVacansWithSmartAddedBefor = new SelfService.Entities.Entities.EmployeesJobVacancies();

                bool IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);

                if (IsMatching != empExistedForJobItem.IsMatching)
                {
                    updatEmpJobsVacansWithSmartAddedBefor.Id = empExistedForJobItem.Id;
                    updatEmpJobsVacansWithSmartAddedBefor.IsMatching = IsMatching;
                    updatEmpJobsVacansWithSmartAddedBefor.EmployeeCode = emp.EmployeeCode;
                    updatEmpJobsVacansWithSmartAddedBefor.EmployeeId = emp.Id;
                    updatEmpJobsVacansWithSmartAddedBefor.EmployeeEmail = emp.EmployeeEmail;
                    updatEmpJobsVacansWithSmartAddedBefor.JobVacancycode = jobVacancy.Code;
                    updatEmpJobsVacansWithSmartAddedBefor.JobVacancyId = jobVacancy.Id;
                    updatExistedEmpVacanciesLst.Add(updatEmpJobsVacansWithSmartAddedBefor);
                    if (IsMatching)
                    { SmartMatchDailyNotificationDetaPreparing(emp, jobVacancy, smartMatchDailyNotificationLst); }
                }

            }

            if (updatExistedEmpVacanciesLst.Count > 0)
            {
                for (int i = 0; i <= updatExistedEmpVacanciesLst.Count; i = i + 100)
                {
                    var editupdatExistedEmpVacanciesLstsLst = updatExistedEmpVacanciesLst.Skip(i).Take(100);
                    _empJobVacanciesRepository.UpdateRange(editupdatExistedEmpVacanciesLstsLst);
                    _unitOfWork.Commit();
                }
            }
            if (smartMatchDailyNotificationLst.Count > 0)
            {
                SmartMatchDailyNotificationUpdate(smartMatchDailyNotificationLst);
            }

        }
        private void AddEmpForJob(List<EmployeeProfile> newEmpLst, JobVacanciesAndSmartMatchSetingDto jobVacancy) {

            List<SelfService.Entities.Entities.EmployeesJobVacancies> addNewEmpsForJobsLst = new List<SelfService.Entities.Entities.EmployeesJobVacancies>();
            List<SmartMatchNotificationDto> smartMatchDailyNotificationLst = new List<SmartMatchNotificationDto>();

            foreach (var newEmpsForJob in newEmpLst)
            {
                SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
                {
                    SmartMatchSeting = new SmartMatchSetingDto
                    {
                        Competency = jobVacancy.IsCompetency,
                        CompetencyMatchPercentage = jobVacancy.CompetencyMatchPercentage,
                        NumOfCompetencyForMatching = jobVacancy.NumOfCompetencyForMatching,
                        Education = jobVacancy.Education,
                        JobFamily = jobVacancy.JobFamily,
                        YearsOfExperience = jobVacancy.YearsOfExperience
                    },
                    EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
                    {
                        EducationLevels = newEmpsForJob.Educations == null ? null : JsonConvert.DeserializeObject<Educations>(newEmpsForJob.Educations),
                        JobfamilyId = newEmpsForJob.JobfamilyCode == null ? null : newEmpsForJob.JobfamilyCode,
                        Yearsofexperience = newEmpsForJob.TotalYearsOfExperience,
                        Competency = newEmpsForJob.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(newEmpsForJob.Competency)
                    },
                    JobInfoForSmatMatch = new JobInfoForSmatMatchDto
                    {
                        EducationLevel = jobVacancy.Educations == null ? null : JsonConvert.DeserializeObject<List<EducationAndExperience>>(jobVacancy.Educations),
                        JobfamilyId = jobVacancy.JobfamilyId == null ? null : jobVacancy.JobfamilyId,
                        Yearsofexperience = jobVacancy.Yearsofexperience,
                        Competency = jobVacancy.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(jobVacancy.Competency)
                    }
                };
                SelfService.Entities.Entities.EmployeesJobVacancies addNewEmpsForJob = new SelfService.Entities.Entities.EmployeesJobVacancies();
                addNewEmpsForJob.IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);
                addNewEmpsForJob.EmployeeCode = newEmpsForJob.EmployeeCode;
                addNewEmpsForJob.EmployeeId = newEmpsForJob.Id;
                addNewEmpsForJob.EmployeeEmail = newEmpsForJob.EmployeeEmail;
                addNewEmpsForJob.JobVacancycode = jobVacancy.Code;
                addNewEmpsForJob.JobVacancyId = jobVacancy.Id;
                addNewEmpsForJobsLst.Add(addNewEmpsForJob);
                if (addNewEmpsForJob.IsMatching == true)
                {
                    SmartMatchDailyNotificationDetaPreparing(newEmpsForJob, jobVacancy, smartMatchDailyNotificationLst);
                }
            }

            if (addNewEmpsForJobsLst.Count > 0)
            {
                for (int i = 0; i <= addNewEmpsForJobsLst.Count; i = i + 100)
                {
                    var InsertNewEmpsForJobsLst = addNewEmpsForJobsLst.Skip(i).Take(100);
                    _empJobVacanciesRepository.AddRange(InsertNewEmpsForJobsLst);
                    _unitOfWork.Commit();
                }
            }
            if (smartMatchDailyNotificationLst.Count > 0)
            {
                SmartMatchDailyNotificationUpdate(smartMatchDailyNotificationLst);
            }

        }

        private void UpdateJobForEmp(EmployeeProfile emp, List<SelfService.Entities.Entities.EmployeesJobVacancies> empExistedForJobLst, List<JobVacanciesAndSmartMatchSetingDto> jobVacancies)
        {

            List<SelfService.Entities.Entities.EmployeesJobVacancies> updatExistedEmpVacanciesLst = new List<SelfService.Entities.Entities.EmployeesJobVacancies>();
            List<SmartMatchNotificationDto> smartMatchDailyNotificationLst = new List<SmartMatchNotificationDto>();

            foreach (var empExistedForJobItem in empExistedForJobLst)
            {
                var jobVacancy = jobVacancies.Where(x => x.Id == empExistedForJobItem.JobVacancyId).FirstOrDefault();

                SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
                {
                    SmartMatchSeting = new SmartMatchSetingDto
                    {
                        Competency = jobVacancy.IsCompetency,
                        CompetencyMatchPercentage = jobVacancy.CompetencyMatchPercentage,
                        NumOfCompetencyForMatching = jobVacancy.NumOfCompetencyForMatching,
                        Education = jobVacancy.Education,
                        JobFamily = jobVacancy.JobFamily,
                        YearsOfExperience = jobVacancy.YearsOfExperience
                    },
                    EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
                    {
                        EducationLevels = emp.Educations == null ? null : JsonConvert.DeserializeObject<Educations>(emp.Educations),
                        JobfamilyId = emp.JobfamilyCode == null ? null : emp.JobfamilyCode,
                        Yearsofexperience = emp.TotalYearsOfExperience,
                        Competency = emp.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(emp.Competency)
                    },
                    JobInfoForSmatMatch = new JobInfoForSmatMatchDto
                    {
                        EducationLevel = jobVacancy.Educations == null ? null : JsonConvert.DeserializeObject<List<EducationAndExperience>>(jobVacancy.Educations),
                        JobfamilyId = jobVacancy.JobfamilyId == null ? null : jobVacancy.JobfamilyId,
                        Yearsofexperience = jobVacancy.Yearsofexperience,
                        Competency = jobVacancy.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(jobVacancy.Competency)
                    }
                };

                SelfService.Entities.Entities.EmployeesJobVacancies updatEmpJobsVacansWithSmartAddedBefor = new SelfService.Entities.Entities.EmployeesJobVacancies();

                bool IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);

                if (IsMatching != empExistedForJobItem.IsMatching)
                {
                    updatEmpJobsVacansWithSmartAddedBefor.Id = empExistedForJobItem.Id;
                    updatEmpJobsVacansWithSmartAddedBefor.IsMatching = IsMatching;
                    updatEmpJobsVacansWithSmartAddedBefor.EmployeeCode = emp.EmployeeCode;
                    updatEmpJobsVacansWithSmartAddedBefor.EmployeeId = emp.Id;
                    updatEmpJobsVacansWithSmartAddedBefor.EmployeeEmail = emp.EmployeeEmail;
                    updatEmpJobsVacansWithSmartAddedBefor.JobVacancycode = jobVacancy.Code;
                    updatEmpJobsVacansWithSmartAddedBefor.JobVacancyId = jobVacancy.Id;
                    updatExistedEmpVacanciesLst.Add(updatEmpJobsVacansWithSmartAddedBefor);
                    if (IsMatching)
                    { SmartMatchDailyNotificationDetaPreparing(emp, jobVacancy, smartMatchDailyNotificationLst); }
                }

            }

            if (updatExistedEmpVacanciesLst.Count > 0)
            {
                for (int i = 0; i <= updatExistedEmpVacanciesLst.Count; i = i + 100)
                {
                    var editupdatExistedEmpVacanciesLstsLst = updatExistedEmpVacanciesLst.Skip(i).Take(100);
                    _empJobVacanciesRepository.UpdateRange(editupdatExistedEmpVacanciesLstsLst);
                    _unitOfWork.Commit();
                }
            }
            if (smartMatchDailyNotificationLst.Count > 0)
            {
                SmartMatchDailyNotificationUpdate(smartMatchDailyNotificationLst);
            }

        }
        private void AddJobForEmp(EmployeeProfile newEmpsForJob, List<JobVacanciesAndSmartMatchSetingDto> jobVacancies)
        {

            List<SelfService.Entities.Entities.EmployeesJobVacancies> addNewEmpsForJobsLst = new List<SelfService.Entities.Entities.EmployeesJobVacancies>();
            List<SmartMatchNotificationDto> smartMatchDailyNotificationLst = new List<SmartMatchNotificationDto>();

            foreach (var jobVacancy in jobVacancies)
            {
                SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
                {
                    SmartMatchSeting = new SmartMatchSetingDto
                    {
                        Competency = jobVacancy.IsCompetency,
                        CompetencyMatchPercentage = jobVacancy.CompetencyMatchPercentage,
                        NumOfCompetencyForMatching = jobVacancy.NumOfCompetencyForMatching,
                        Education = jobVacancy.Education,
                        JobFamily = jobVacancy.JobFamily,
                        YearsOfExperience = jobVacancy.YearsOfExperience
                    },
                    EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
                    {
                        EducationLevels = newEmpsForJob.Educations == null ? null : JsonConvert.DeserializeObject<Educations>(newEmpsForJob.Educations),
                        JobfamilyId = newEmpsForJob.JobfamilyCode,
                        Yearsofexperience = newEmpsForJob.TotalYearsOfExperience,
                        Competency = newEmpsForJob.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(newEmpsForJob.Competency)
                    },
                    JobInfoForSmatMatch = new JobInfoForSmatMatchDto
                    {
                        EducationLevel = jobVacancy.Educations == null ? null : JsonConvert.DeserializeObject<List<EducationAndExperience>>(jobVacancy.Educations),
                        JobfamilyId = jobVacancy.JobfamilyId,
                        Yearsofexperience = jobVacancy.Yearsofexperience,
                        Competency = jobVacancy.Competency == null ? null : JsonConvert.DeserializeObject<List<CompetencyDto>>(jobVacancy.Competency)
                    }
                };
                SelfService.Entities.Entities.EmployeesJobVacancies addNewEmpsForJob = new SelfService.Entities.Entities.EmployeesJobVacancies();
                addNewEmpsForJob.IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);
                addNewEmpsForJob.EmployeeCode = newEmpsForJob.EmployeeCode;
                addNewEmpsForJob.EmployeeId = newEmpsForJob.Id;
                addNewEmpsForJob.EmployeeEmail = newEmpsForJob.EmployeeEmail;
                addNewEmpsForJob.JobVacancycode = jobVacancy.Code;
                addNewEmpsForJob.JobVacancyId = jobVacancy.Id;
                addNewEmpsForJobsLst.Add(addNewEmpsForJob);
                if (addNewEmpsForJob.IsMatching == true)
                {
                    SmartMatchDailyNotificationDetaPreparing(newEmpsForJob, jobVacancy, smartMatchDailyNotificationLst);
                }
                break;
            }

            if (addNewEmpsForJobsLst.Count > 0)
            {
                for (int i = 0; i <= addNewEmpsForJobsLst.Count; i = i + 100)
                {
                    var InsertNewEmpsForJobsLst = addNewEmpsForJobsLst.Skip(i).Take(100);
                    _empJobVacanciesRepository.AddRange(InsertNewEmpsForJobsLst);
                    _unitOfWork.Commit();
                }
            }
            if (smartMatchDailyNotificationLst.Count > 0)
            {
                SmartMatchDailyNotificationUpdate(smartMatchDailyNotificationLst);
            }
        }
        #endregion
    
        public async Task<ServiceOutput> GetListOfEmployeesMatched(string jobCode)
        {
            try
            {
                //var JobEntity = _jobVacancyRepository.Get(x => x.JobCode == jobCode &&
                //                                ((DateTime)x.StartDatePosting).Date <= DateTime.Now.Date &&
                //                                ((DateTime)x.EndDatePosting) >= DateTime.Now.Date &&
                //                                x.ParamAppliedDuringSmartMatchJobConfigurationsId == x.ParamAppliedDuringSmartMatchJobConfigurations.Id &&
                //                                x.RequestStatusId == 2, 
                //                        includes: src => src.ParamAppliedDuringSmartMatchJobConfigurations);

                var employees = await _empJobVacanciesRepository.FindAllAsync(x => x.JobVacancycode == jobCode && x.IsMatching == true);
                var emails = employees.Select(x => x.EmployeeEmail).ToList();
                return GetResponse(emails);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
    }
}
