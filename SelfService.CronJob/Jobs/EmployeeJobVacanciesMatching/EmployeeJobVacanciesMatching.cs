using Microsoft.EntityFrameworkCore;
using SelfService.CronJob.Jobs.JobVacancies.Dto;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeesJobVacanciesDTO;
using SelfService.Domain.DTO.SmartMatchDailyNotificationsDto;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using Youxel.EntityFramework;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using AutoMapper;
using SelfService.Integration.Repositories.NotificationRepository;
using SelfService.Integration.Repositories.NotificationRepository.Dto;
using Youxel.Dtos;
using System.Threading;
using SelfService.Integration.Repositories.NotificationRepository.Dto.EMSDTO;
using System.Threading.Tasks;
using SelfService.Domain.Lookup.EMS;

namespace SelfService.CronJob.Jobs.EmployeeJobVacanciesMatching
{
  public  class EmployeeJobVacanciesMatching: IEmployeeJobVacanciesMatching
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
        public EmployeeJobVacanciesMatching(
            IJobVacancyRepository jobVacancyRepository,  
            IEmployeesJobVacanciesRepository empJobVacanciesRepository,
            IUnitOfWork unitOfWork, IConfiguration configuration,
            ISmartMatchDailyNotificationRepository smartMatchDailyNotificationRepository,
            ISmartMatchNotificationHistoryRepository smartMatchNotificationHistoryRepository, IMapper mapper,
            INotificationRepository notificationRepository, IEmployeeProfileRepository employeeProfileRepository)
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
        }

        //public void MatchEmployeeForJobVacancy()
        //{

        //    List<EmployeesJobVacanciesBridgDto> empJoblst = _empJobVacanciesRepository.GetEmployeesJobVacancies();
        //    List<JobVacanciesAndSmartMatchSetingDto> jobVacancylst = _jobVacancyRepository.GetJobVacancies((int)Domain.Enum.Status.InProgress);

        //    var newJobsForEmpLst = jobVacancylst.Where(p => empJoblst.All(emp => emp.JobVacancyId != p.Id && emp.IsMatching!= null)).ToList();
        //    var newEmpsForJobsLst = empJoblst.Where(x => x.IsMatching == null).ToList();
        //    var existedEmpVacanciesLst = empJoblst.Where(x => x.IsMatching != null && jobVacancylst.Any(j=>j.Id==x.JobVacancyId)).ToList();
        //    List<EmployeesJobVacanciesBridgDto> emplst = empJoblst.GroupBy(x=>x.Id).Select(co => co.FirstOrDefault()).ToList();

        //    List<EmployeesJobVacancies> addNewJobsForEmpLst = new List<EmployeesJobVacancies>();
        //    List<EmployeesJobVacancies> addNewEmpsForJobsLst = new List<EmployeesJobVacancies>();
        //    List<EmployeesJobVacancies> updatExistedEmpVacanciesLst = new List<EmployeesJobVacancies>();
        //    List<SmartMatchNotificationDto> smartMatchDailyNotificationLst = new List<SmartMatchNotificationDto>();

        //    foreach (var newJobsForEmp in newJobsForEmpLst)
        //    {
        //        foreach (var empJobVanc in emplst)
        //        {
        //            EmployeesJobVacancies empJobVacncy = new EmployeesJobVacancies();
        //            SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
        //            {
        //                SmartMatchSeting = new SmartMatchSetingDto
        //                {
        //                 Competency= newJobsForEmp.IsCompetency,
        //                 CompetencyMatchPercentage=newJobsForEmp.CompetencyMatchPercentage,
        //                NumOfCompetencyForMatching=newJobsForEmp.NumOfCompetencyForMatching,
        //                 Education = newJobsForEmp.Education,
        //                JobFamily=newJobsForEmp.JobFamily,
        //                YearsOfExperience=newJobsForEmp.YearsOfExperience},
        //                EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
        //                {
        //                    EducationLevels = JsonConvert.DeserializeObject<List<Educations>>(empJobVanc.EducationLevels),
        //                    JobfamilyId =empJobVanc.JobfamilyId,
        //                    Yearsofexperience=empJobVanc.Yearsofexperience,
        //                },
        //                JobInfoForSmatMatch = new JobInfoForSmatMatchDto
        //                {
        //                    EducationLevel = JsonConvert.DeserializeObject<Educations>(newJobsForEmp.Educations),
        //                    JobfamilyId =newJobsForEmp.JobfamilyId,
        //                Yearsofexperience=newJobsForEmp.Yearsofexperience
        //                }
        //            };
        //            empJobVacncy.IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);
        //            empJobVacncy.EmployeeCode = empJobVanc.EmployeeCode;
        //            empJobVacncy.EmployeeId = empJobVanc.Id;
        //            empJobVacncy.JobVacancycode = newJobsForEmp.Code;
        //            empJobVacncy.JobVacancyId = newJobsForEmp.Id;
        //            empJobVacncy.EmployeeEmail = empJobVanc.EmployeeEmail;
        //            addNewJobsForEmpLst.Add(empJobVacncy);
        //            if (empJobVacncy.IsMatching==true)
        //            {
        //                SmartMatchDailyNotificationDetaPreparing(empJobVanc, newJobsForEmp, smartMatchDailyNotificationLst);
        //            }
        //        }
        //    }

        //    foreach (var newJobsForEmp in jobVacancylst) {

        //        foreach (var newEmpsForJob in newEmpsForJobsLst)
        //        {
        //                SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
        //                {
        //                    SmartMatchSeting = new SmartMatchSetingDto
        //                    {
        //                        Competency = newJobsForEmp.IsCompetency,
        //                        CompetencyMatchPercentage = newJobsForEmp.CompetencyMatchPercentage,
        //                        NumOfCompetencyForMatching = newJobsForEmp.NumOfCompetencyForMatching,
        //                        Education = newJobsForEmp.Education,
        //                        JobFamily = newJobsForEmp.JobFamily,
        //                        YearsOfExperience = newJobsForEmp.YearsOfExperience
        //                    },
        //                    EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
        //                    {
        //                        EducationLevels = JsonConvert.DeserializeObject<List<Educations>>(newEmpsForJob.EducationLevels),
        //                        JobfamilyId = newEmpsForJob.JobfamilyId,
        //                        Yearsofexperience = newEmpsForJob.Yearsofexperience,
        //                    },
        //                    JobInfoForSmatMatch = new JobInfoForSmatMatchDto
        //                    {
        //                        EducationLevel = JsonConvert.DeserializeObject<Educations>(newJobsForEmp.Educations),
        //                        JobfamilyId = newJobsForEmp.JobfamilyId,
        //                        Yearsofexperience = newJobsForEmp.Yearsofexperience
        //                    }
        //                };
        //                EmployeesJobVacancies addNewEmpsForJob = new EmployeesJobVacancies();
        //                addNewEmpsForJob.IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);
        //                addNewEmpsForJob.EmployeeCode = newEmpsForJob.EmployeeCode;
        //                addNewEmpsForJob.EmployeeId = newEmpsForJob.Id;
        //                addNewEmpsForJob.EmployeeEmail = newEmpsForJob.EmployeeEmail;
        //                addNewEmpsForJob.JobVacancycode = newJobsForEmp.Code;
        //                addNewEmpsForJob.JobVacancyId = newJobsForEmp.Id;
        //                addNewEmpsForJobsLst.Add(addNewEmpsForJob);
        //            if (addNewEmpsForJob.IsMatching == true)
        //            {
        //                SmartMatchDailyNotificationDetaPreparing(newEmpsForJob, newJobsForEmp, smartMatchDailyNotificationLst);
        //            }



        //        }
        //    }
              
            

        //    foreach (var empJobsVacansWithSmartAddedBefor in existedEmpVacanciesLst)
        //    {
        //        var jobsForEmp = jobVacancylst.Where(x => x.Id == empJobsVacansWithSmartAddedBefor.JobVacancyId).FirstOrDefault();

        //        SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy = new SmartMatchEmpJobVacancyDto
        //        {
        //            SmartMatchSeting = new SmartMatchSetingDto
        //            {
        //                Competency = jobsForEmp.IsCompetency,
        //                CompetencyMatchPercentage = jobsForEmp.CompetencyMatchPercentage,
        //                NumOfCompetencyForMatching = jobsForEmp.NumOfCompetencyForMatching,
        //                Education = jobsForEmp.Education,
        //                JobFamily = jobsForEmp.JobFamily,
        //                YearsOfExperience = jobsForEmp.YearsOfExperience
        //            },
        //            EmpInfoForSmatMatch = new EmpInfoForSmatMatchDto
        //            {
        //                EducationLevels = JsonConvert.DeserializeObject<List<Educations>>(empJobsVacansWithSmartAddedBefor.EducationLevels),
        //                JobfamilyId = empJobsVacansWithSmartAddedBefor.JobfamilyId,
        //                Yearsofexperience = empJobsVacansWithSmartAddedBefor.Yearsofexperience,
        //            },
        //            JobInfoForSmatMatch = new JobInfoForSmatMatchDto
        //            {
        //                EducationLevel = JsonConvert.DeserializeObject<Educations>(jobsForEmp.Educations),
        //                JobfamilyId = jobsForEmp.JobfamilyId,
        //                Yearsofexperience = jobsForEmp.Yearsofexperience
        //            }
        //        };

        //        EmployeesJobVacancies updatEmpJobsVacansWithSmartAddedBefor = new EmployeesJobVacancies();

        //        bool IsMatching = IsMatchEmpForJob(smartMatchEmpJobVacancy);

        //        if(IsMatching != empJobsVacansWithSmartAddedBefor.IsMatching)
        //        {
        //            updatEmpJobsVacansWithSmartAddedBefor.Id = empJobsVacansWithSmartAddedBefor.EmpJobVacancyId.Value;
        //            updatEmpJobsVacansWithSmartAddedBefor.IsMatching = IsMatching;
        //            updatEmpJobsVacansWithSmartAddedBefor.EmployeeCode = empJobsVacansWithSmartAddedBefor.EmployeeCode;
        //            updatEmpJobsVacansWithSmartAddedBefor.EmployeeId = empJobsVacansWithSmartAddedBefor.Id;
        //            updatEmpJobsVacansWithSmartAddedBefor.EmployeeEmail = empJobsVacansWithSmartAddedBefor.EmployeeEmail;
        //            updatEmpJobsVacansWithSmartAddedBefor.JobVacancycode = jobsForEmp.Code;
        //            updatEmpJobsVacansWithSmartAddedBefor.JobVacancyId = jobsForEmp.Id;
        //            updatExistedEmpVacanciesLst.Add(updatEmpJobsVacansWithSmartAddedBefor);
        //            SmartMatchDailyNotificationDetaPreparing(empJobsVacansWithSmartAddedBefor, jobsForEmp, smartMatchDailyNotificationLst);
        //        }
              
        //    }

        //    if (addNewJobsForEmpLst.Count > 0)
        //    {
        //        for (int i = 0; i <= addNewJobsForEmpLst.Count; i = i+100)
        //        {
        //            var InsertNewJobsForEmpLst = addNewJobsForEmpLst.Skip(i).Take(100);
        //            _empJobVacanciesRepository.AddRange(InsertNewJobsForEmpLst);
        //            _unitOfWork.Commit();
        //        }
        //    }

        //    if (addNewEmpsForJobsLst.Count > 0)
        //    {
        //        for (int i = 0; i <= addNewEmpsForJobsLst.Count; i = i + 100)
        //        {
        //            var InsertNewEmpsForJobsLst = addNewEmpsForJobsLst.Skip(i).Take(100);
        //            _empJobVacanciesRepository.AddRange(InsertNewEmpsForJobsLst);
        //            _unitOfWork.Commit();
        //        }
        //    }

        //    if (updatExistedEmpVacanciesLst.Count > 0)
        //    {
        //        for (int i = 0; i <= updatExistedEmpVacanciesLst.Count; i = i + 100)
        //        {
        //            var editupdatExistedEmpVacanciesLstsLst = updatExistedEmpVacanciesLst.Skip(i).Take(100);
        //            _empJobVacanciesRepository.UpdateRange(editupdatExistedEmpVacanciesLstsLst);
        //            _unitOfWork.Commit();
        //        }
        //    }
        //    if (smartMatchDailyNotificationLst.Count > 0) {
        //        SmartMatchDailyNotificationUpdate(smartMatchDailyNotificationLst);
        //    }
        //}
        //public void SendEmailForEmpIsMatch()
        //{
        //    List<SmartMatchDailyNotification> smartMatchDailyNotEntities = _smartMatchDailyNotificationRepository.GetAll().ToList();
        //   var smartMatchDailyNotGroubByJobVacnsId = smartMatchDailyNotEntities.GroupBy(u => u.JobVacancyId).Select(grp => grp.ToList());

        //    if (smartMatchDailyNotEntities.Count > 0) {
               
        //        foreach (var itemsJob in smartMatchDailyNotGroubByJobVacnsId)
        //        {
        //            SendEmailTemplateDto sendEmailTemplate = new SendEmailTemplateDto();
        //            List<string> emialLst = itemsJob.Select(x => x.EmployeeEmail).ToList();
        //            sendEmailTemplate.Subject =(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName== Language.En.ToString().ToLower()) ? "New internal job matches your profile" : "وظيفة شاغرة تناسب مهاراتك";
        //            sendEmailTemplate.Emails = emialLst;
        //            sendEmailTemplate.TemplateCode = _configuration["SmartMatchNotificate:tempCode"];
        //            var Details = JsonConvert.DeserializeObject<SmartMatchDailyNotificationDetailsDto>(itemsJob[0].Details);
        //            sendEmailTemplate.Parameters = new Dictionary<string, string>();
        //            //sendEmailTemplate.Parameters.Add("$compatancy", Details.Competency);
        //            sendEmailTemplate.Parameters.Add("$empNamAr", Details.Education.NameAr);
        //            sendEmailTemplate.Parameters.Add("$empNamEn", Details.Education.NameEn);
        //            sendEmailTemplate.Parameters.Add("$jobTitleAr", Details.JobeTitle.NameAr);
        //            sendEmailTemplate.Parameters.Add("$jobTitleEn", Details.JobeTitle.NameEn);
        //            sendEmailTemplate.Parameters.Add("$sectoreAr", Details.Sectore.NameAr);
        //            sendEmailTemplate.Parameters.Add("$sectoreEn", Details.Sectore.NameEn);
        //            sendEmailTemplate.Parameters.Add("$educatLevelAr", Details.Education.NameAr);
        //            sendEmailTemplate.Parameters.Add("$educatLevelEn", Details.Education.NameEn);
        //            sendEmailTemplate.Parameters.Add("$urlJob", Details.JobeUrl);
        //            var result = _notificationRepository.SendEmailTemplate(sendEmailTemplate);
        //        }
        //    }
        //}
        //public void SendNotificatForEmpIsMatch()
        //{
        //    List<SmartMatchDailyNotification> smartMatchDailyNotEntities = _smartMatchDailyNotificationRepository.GetAll().ToList();
        //    var smartMatchDailyNotGroubByJobVacnsId = smartMatchDailyNotEntities.GroupBy(u => u.JobVacancyId).Select(grp => grp.ToList());

        //    if (smartMatchDailyNotEntities.Count > 0)
        //    {

        //        foreach (var itemsJob in smartMatchDailyNotGroubByJobVacnsId)
        //        {
        //            var Details = JsonConvert.DeserializeObject<SmartMatchDailyNotificationDetailsDto>(itemsJob[0].Details);
        //            NotificationInAppEmsServiceDto notificationInAppEmsService = new NotificationInAppEmsServiceDto();
        //            notificationInAppEmsService.Type = "SmaryMatchNotificat".ToLower();
        //            notificationInAppEmsService.UserEmailLs= itemsJob.Select(x => x.EmployeeEmail).ToList();
        //            notificationInAppEmsService.NotificationInApp.MessageAr = "وظيفة شاغرة تناسب مهاراتك  -المسمى الوظيفي" + " " + Details.JobeTitle.NameAr;
        //            notificationInAppEmsService.NotificationInApp.MessageEn = "New internal job matches your profile"+" "+ Details.JobeTitle.NameEn;
        //            var result = _notificationRepository.SendNotificationInAppEmsService(notificationInAppEmsService);
        //        }
        //    }
        //}


        //#region Private Method
        //private bool IsMatchEmpForJob(SmartMatchEmpJobVacancyDto smartMatchEmpJobVacancy)
        //{

        //    if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false && smartMatchEmpJobVacancy.SmartMatchSeting.Education == false && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
        //    }
        //    else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id));
        //    }
        //    else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == false && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id)) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
        //    }
        //    else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == false && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience);
        //    }
        //    else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == false && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
        //    }
        //    else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == false)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id)) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience);
        //    }
        //    else if (smartMatchEmpJobVacancy.SmartMatchSeting.YearsOfExperience == true && smartMatchEmpJobVacancy.SmartMatchSeting.Education == true && smartMatchEmpJobVacancy.SmartMatchSeting.JobFamily == true)
        //    {
        //        return (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.Yearsofexperience >= smartMatchEmpJobVacancy.JobInfoForSmatMatch.Yearsofexperience) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.EducationLevels.Any(x => x.Degree.Id == smartMatchEmpJobVacancy.JobInfoForSmatMatch.EducationLevel.Degree.Id)) && (smartMatchEmpJobVacancy.EmpInfoForSmatMatch.JobfamilyId == smartMatchEmpJobVacancy.JobInfoForSmatMatch.JobfamilyId);
        //    }

        //    return false;
        //}
        //private bool IsMatchCompatncyMaturty(List<Competency> empComp, List<Competency> joCompb, float CompetencyMatchPercentage, int NumOfCompetencyForMatching)
        //{
        //    List<int> joCompbIds = joCompb.Select(x => x.Id).ToList();

        //    var jobEmpCompetencyLst = empComp.Where(p => joCompb.All(p2 => p2.Id != p.Id)).ToList();

        //    if (jobEmpCompetencyLst.Count >= NumOfCompetencyForMatching)
        //    {

        //        float totalMaturityComp = (joCompb.Sum(x => x.Maturity.value) * CompetencyMatchPercentage) / 100;
        //        float totalEmpComp = jobEmpCompetencyLst.Sum(x => x.Maturity.value);
        //        return totalEmpComp >= totalMaturityComp;
        //    }

        //    return false;
        //}
        //private void SmartMatchDailyNotificationDetaPreparing(EmployeesJobVacanciesBridgDto empObj, JobVacanciesAndSmartMatchSetingDto jobObj, List<SmartMatchNotificationDto> smartMatchDailyNotificationLst)
        //{
        //    // Details Model
        //    SmartMatchDailyNotificationDetailsDto smartMatchDataNotificateData = new SmartMatchDailyNotificationDetailsDto()
        //    {
        //        Education = new EducationDto(),
        //        Emp = new EmpDto(),
        //        JobeTitle = new JobeTitleDto(),
        //        Sectore = new SectoreDto()
        //    };
        //    smartMatchDataNotificateData.Education.NameAr = jobObj.EducationNameAR;
        //    smartMatchDataNotificateData.Education.NameEn = jobObj.EducationNameEN;
        //    smartMatchDataNotificateData.JobeTitle.NameAr = jobObj.JobTitleAR;
        //    smartMatchDataNotificateData.JobeTitle.NameEn = jobObj.JobTitleEN;
        //    smartMatchDataNotificateData.Sectore.NameAr = jobObj.SectorAR;
        //    smartMatchDataNotificateData.Sectore.NameEn = jobObj.SectorEN;
        //    smartMatchDataNotificateData.Competency = jobObj.Competency;
        //    smartMatchDataNotificateData.JobeUrl = _jobeUrl + "/inbox/jobVacanciesDetails/" + jobObj.Id;
        //    smartMatchDataNotificateData.Emp.NameAr = empObj.EmployeeNameAr;
        //    smartMatchDataNotificateData.Emp.NameEn = empObj.EmployeeNameEn;
        //    // obj for SmartMatchDailyNotification
        //    SmartMatchNotificationDto smartMatchDailyNotification = new SmartMatchNotificationDto();
        //    smartMatchDailyNotification.JobVacancyId = jobObj.Id;
        //    smartMatchDailyNotification.EmployeeId = empObj.Id;
        //    smartMatchDailyNotification.EmployeeEmail = empObj.EmployeeEmail;
        //    smartMatchDailyNotification.Details = JsonConvert.SerializeObject(smartMatchDataNotificateData);
        //    smartMatchDailyNotificationLst.Add(smartMatchDailyNotification);
        //}
        //private void SmartMatchDailyNotificationUpdate(List<SmartMatchNotificationDto> smartMatchDailyNotificationLst)
        //{
        //    List<SmartMatchDailyNotification> smartMatchDailyNotExistedEntities = _smartMatchDailyNotificationRepository.GetAll().ToList();

        //    if (smartMatchDailyNotExistedEntities.Count > 0)
        //    {
        //        _smartMatchDailyNotificationRepository.DeleteRange(smartMatchDailyNotExistedEntities);

        //        List<SmartMatchNotificationDto> smartMatchDailyNotExistedLst = _mapper.Map<List<SmartMatchDailyNotification>, List<SmartMatchNotificationDto>>(smartMatchDailyNotExistedEntities);
        //        List<SmartMatchNotificationHistory> smartMatchDailyHistoryEntities = _mapper.Map<List<SmartMatchNotificationDto>, List<SmartMatchNotificationHistory>>(smartMatchDailyNotExistedLst);

        //        for (int i = 0; i <= smartMatchDailyHistoryEntities.Count; i = i + 100)
        //        {
        //            var InsertSmartMatchDailyHistoryEntitiesLst = smartMatchDailyHistoryEntities.Skip(i).Take(100);
        //            _smartMatchNotificationHistoryRepository.AddRange(InsertSmartMatchDailyHistoryEntitiesLst);
        //            _unitOfWork.Commit();
        //        }
        //    }

        //    List<SmartMatchDailyNotification> smartMatchDailyNotificationNewLst = _mapper.Map<List<SmartMatchNotificationDto>, List<SmartMatchDailyNotification>>(smartMatchDailyNotificationLst);
        //    for (int i = 0; i <= smartMatchDailyNotificationNewLst.Count; i = i + 100)
        //    {
        //        var InsertSmartMatchDailyNotificationNewLst = smartMatchDailyNotificationNewLst.Skip(i).Take(100);
        //        _smartMatchDailyNotificationRepository.AddRange(InsertSmartMatchDailyNotificationNewLst);
        //        _unitOfWork.Commit();
        //    }
        //}
        //#endregion


    }
}
