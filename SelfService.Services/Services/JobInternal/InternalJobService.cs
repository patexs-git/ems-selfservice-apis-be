using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.CompensationJobVacancyApplications;
using SelfService.Domain.DTO.JobInternal;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;
using SelfService.Services.Services.JobApplication.Dto;
using SelfService.Services.Services.JobInternal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Status = SelfService.Domain.Enum.Status;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Services.Helpers.EMS.CompetencyPreaparing;
using Microsoft.Extensions.Logging;
using System.Dynamic;
using SelfService.Domain.Lookup.EMS;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using DocumentFormat.OpenXml.Spreadsheet;
using SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask;
using SelfService.Integration.Repositories.BpmRepository;

namespace SelfService.Services.Services.JobInternal
{
    public class InternalJobService : ServiceResponse, IInternalJobService
    {

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IConfiguration _configuration;
        private readonly IDelegationsRepository _delegationsRepository;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IEMSRepository _emsRepository;

        private readonly IK9ConfigurationsRepository _k9ConfigurationsRepository;
        private readonly IRelocationConfigurationsRepository _relocationConfigurationsRepository;
        private readonly IDistantLocationConfigurationsRepository _distantLocationConfigurationsRepository;
        private readonly ITransportationConfigurationsRepository _transportationConfigurationsRepository;
        private readonly IHousingConfigurationsRepository _housingConfigurationsRepository;
        private readonly IFieldPortAllowanceConfigurationsRepository _fieldPortAllowanceConfigurationsRepository;
        private readonly IJobApplicationCompensationDataRepository _jobApplicationCompensationDataRepository;
        private readonly IEmployeeProfileRepository _empProfileRepository;
        private readonly ILogger _logger;
        private readonly ISpecialCircuTransferRequestInternalServices _specialCircuTransferRequestInternalServices;
        private readonly ITaskRepository _taskRepository;
        private readonly IBpmRepository _bpmRepository;
        private readonly IRepository<ParamAppliedDuringSmartMatchJobConfigurations> _paramAppliedDuringSmartMatchJobConfigurations;

        public InternalJobService(IMapper mapper, IUnitOfWork uow, IConfiguration configuration,
            IDelegationsRepository delegationsRepository, IJobApplicationRepository jobApplicationRepository,
            IEMSRepository emsRepository, IK9ConfigurationsRepository k9ConfigurationsRepository,
       IRelocationConfigurationsRepository relocationConfigurationsRepository, IDistantLocationConfigurationsRepository distantLocationConfigurationsRepository,
        ITransportationConfigurationsRepository transportationConfigurationsRepository, IHousingConfigurationsRepository housingConfigurationsRepository,
        IFieldPortAllowanceConfigurationsRepository fieldPortAllowanceConfigurationsRepository, IJobApplicationCompensationDataRepository jobApplicationCompensationDataRepository,
        IEmployeeProfileRepository empProfileRepository,
        ILogger<InternalJobService> logger,
        ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices,
        ITaskRepository taskRepository, IBpmRepository bpmRepository)
        {
            _uow = uow;
            _configuration = configuration;
            _delegationsRepository = delegationsRepository;
            _mapper = mapper;
            _jobVacancyRepository = _uow.GetRepository<IJobVacancyRepository>();
            _jobApplicationRepository = jobApplicationRepository;
            _emsRepository = emsRepository;
            _k9ConfigurationsRepository = k9ConfigurationsRepository;
            _relocationConfigurationsRepository = relocationConfigurationsRepository;
            _distantLocationConfigurationsRepository = distantLocationConfigurationsRepository;
            _transportationConfigurationsRepository = transportationConfigurationsRepository;
            _housingConfigurationsRepository = housingConfigurationsRepository;
            _fieldPortAllowanceConfigurationsRepository = fieldPortAllowanceConfigurationsRepository;
            _jobApplicationCompensationDataRepository = jobApplicationCompensationDataRepository;
            _empProfileRepository = empProfileRepository;
            _logger = logger;
            _specialCircuTransferRequestInternalServices = specialCircuTransferRequestInternalServices;
            _taskRepository = taskRepository;
            _bpmRepository = bpmRepository;
            _paramAppliedDuringSmartMatchJobConfigurations = uow.GetRepository<IRepository<ParamAppliedDuringSmartMatchJobConfigurations>>();
        }


        public async Task<ServiceOutput> GetAllJobVacancies(JobVacencyFilterRequest filter)
        {
            try
            {
                var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);

                var MyJobdata = new List<JobVacancyListDto>();

                var MyJob = await _jobVacancyRepository.FindPagedAsync(x =>

                (filter.YearExperienceFrom == null || x.TotalYearsOfExperience >= filter.YearExperienceFrom) &&
                  (filter.YearExperienceFrom == null || filter.YearExperienceTo == null || x.TotalYearsOfExperience <= filter.YearExperienceTo) &&
                   (filter.DatePostfrom == null || (x.StartDatePosting >= filter.DatePostfrom)) &&
                    (filter.DatePostfrom == null || filter.DatePostTo == null || (x.StartDatePosting <= filter.DatePostTo)) &&
                     (filter.DateRelaseFrom == null || (x.Request != null && x.Request.CreatedDate >= filter.DateRelaseFrom)) &&
                    (filter.DateRelaseFrom == null || filter.DateRelaseTo == null || (x.Request != null && x.Request.CreatedDate <= filter.DateRelaseTo))
                    //&& (filter.EducationList == null || !filter.EducationList.Any() || filter.EducationList.Select(x => x.Id).Contains(x.EducationLevelId))
                    && x.JobStatusId != (int)Status.Closed && x.ToBeRecruited.Value
                    && (
                    (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

                    ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
                    (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
                    (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

                    ((x.DepartmentCode != null && emp.DepartmentCode != null && x.DepartmentCode == emp.DepartmentCode) ||
                    (x.DepartmentCode == null && emp.DepartmentCode == null) ||
                    (x.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

                    ((x.DevisionCode != null && emp.DevisionCode != null && x.DevisionCode == emp.DevisionCode) ||
                    (x.DevisionCode == null && emp.DevisionCode == null) ||
                    (x.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

                    ((x.SectionCode != null && emp.SectionCode != null && x.SectionCode == emp.SectionCode) ||
                    (x.SectionCode == null && emp.SectionCode == null) ||
                    (x.SectionCode != null && emp.SectionCode == null)) && // end section condition

                   ((x.UnitCode != null && emp.UnitCode != null && x.UnitCode == emp.UnitCode) ||
                   (x.UnitCode == null && emp.UnitCode == null) ||
                   (x.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels

                    ),
               include:
                    src => src.Include(ta => ta.Request)
                        .Include(ta => ta.JobStatus),
               skip: (int)filter.Skip, take: (int)filter.Take == 0 ? 10 : (int)filter.Take);

                MyJobdata = _mapper.Map<List<JobVacancy>, List<JobVacancyListDto>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);


                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });
            }
            catch(Exception ex)
            {
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }


        public async Task<ServiceOutput> GetJobVacancyByCode(string JobCode)
        {
            var MyJob = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Code == JobCode, include:
                src => src.Include(ta => ta.Request)
                    .Include(ta => ta.RequestStatus));
            var MyJobdata = _mapper.Map<JobVacancy, JobVacancyDto>(MyJob);
            return GetResponse(MyJobdata);
        }



        //private async Task<ServiceOutput> SaveJobVacancies(List<JobVacancyResponse> jobs)
        //{
        //    foreach (var job in jobs)
        //    {
        //        var data = _mapper.Map<JobVacancyResponse, JobVacancy>(job);
        //        var FetchJob = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Code == data.Code);
        //        if (FetchJob != null)
        //        {
        //            data.Id = FetchJob.Id;
        //            data.CreatedDate = FetchJob.CreatedDate;
        //            data.CreatedById = FetchJob.CreatedById;
        //            data.CreatedByName = FetchJob.CreatedByName;
        //            await _jobVacancyRepository.UpdateAsync(data);
        //        }
        //        else
        //        {
        //            _jobVacancyRepository.Add(data);
        //        }

        //    }

        // var result=   await _uow.CommitAsync();
        //    if(result>0)
        //    return GetResponse(true);

        //    return GetResponse(false);


        //}

        public async Task<ServiceOutput> GetEmployeeJobVacancies(EmployeeJobVacencyFilterRequest filter, string userEmail)
        {

            var MyJobdata = new List<EmployeeJobVacancyListDto>();

            var MyJob = await _jobVacancyRepository.FindPagedAsync(x =>

                (filter.YearexperienceFrom == null || x.TotalYearsOfExperience >= filter.YearexperienceFrom) &&
                (filter.YearexperienceFrom == null || filter.YearexperienceTo == null || x.TotalYearsOfExperience <= filter.YearexperienceTo) &&
                (filter.DateRelaseFrom == null || (x.Request != null && x.Request.CreatedDate.Date >= filter.DateRelaseFrom.Value.Date)) &&
                (filter.DateRelaseFrom == null || filter.DateRelaseTo == null || (x.Request != null && x.Request.CreatedDate.Date <= filter.DateRelaseTo.Value.Date)) &&
                //(filter.EducationList == null || !filter.EducationList.Any() || filter.EducationList.Select(x => x.Id).Contains(x.EducationLevelId)) &&
                (filter.JobTitleList == null || !filter.JobTitleList.Any() || filter.JobTitleList.Select(x => x.Id).Contains(x.Code)) &&

                (filter.MatchStatus == null && (x.EmployeesJobVacancies.Any(v => v.EmployeeEmail.ToLower() == userEmail.ToLower() && v.JobVacancyId == x.Id)) ||
                (filter.MatchStatus != null && (x.EmployeesJobVacancies.Any(v => v.EmployeeEmail.ToLower() == userEmail.ToLower() && v.JobVacancyId == x.Id && v.IsMatching == filter.MatchStatus)))) &&
                
                (x.RequestStatusId == (int)Status.InProgress) &&
                (x.StartDatePosting <= DateTime.Now && DateTime.Now.Date <= x.EndDatePosting),
                //(filter.MyApplication == false || (x.RequestId != null && x.Request.CreatedByEmail == userEmail)),
                include:
                src => src.Include(ta => ta.Request)
                    .Include(ta => ta.RequestStatus)
                    .Include(ta => ta.EmployeesJobVacancies),
                    skip: (int)filter.Skip, take: (int)filter.Take
                    );

            MyJobdata = MyJob.Item2.Select(x => new EmployeeJobVacancyListDto
            {
                Code = x.Code,
                id = x.Id,
                dateRelase = x.Request.CreatedDate,
                sectorAr = x.SectorAR,
                sectorEn = x.SectorEN,
                jobTitleAr = x.JobTitleAR,
                jobTitleEn = x.JobTitleEN,
                Yearsofexperience = x.TotalYearsOfExperience,
                RequestStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "EN".ToString().ToLower() ? x.RequestStatus.NameEn : x.RequestStatus.NameAr,
                StatusCode = x.RequestStatus.StatusCode,
                matchStatus = x.EmployeesJobVacancies != null && x.EmployeesJobVacancies.Count() > 0 ? x.EmployeesJobVacancies.FirstOrDefault(v => v.EmployeeEmail.ToLower() == userEmail.ToLower() && v.JobVacancyId == x.Id)?.IsMatching : null
            }).ToList();
            //MyJobdata = _mapper.Map<List<JobVacancy>, List<EmployeeJobVacancyListDto>>(MyJob.Item2.ToList());

            if (MyJobdata == null)
                return GetResponse(null, null, false);

            return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });
        }

        public async Task<ServiceOutput> GetJobVacancyInterviewPanel(string requestOrder)
        {
            var jobVacancy = await _jobVacancyRepository.GetAsync(c => c.RequestOrder == requestOrder);
            if (jobVacancy == null)
                return GetResponse(null, "ERR_Internal_23", false);

            var committeeEmails = jobVacancy.InterviewPanel.Split(',').ToList();
            var committeeUsernames = new List<string>();
            foreach (var committeeUsername in committeeEmails)
                committeeUsernames.Add(Regex.GetUserId(committeeUsername));

            var data = new GetInterviewPanelDto
            {
                CommitteeUsernames = committeeUsernames,
                HRUsername = jobVacancy.HRBPEmail.Contains("@") ? Regex.GetUserId(jobVacancy.HRBPEmail) : jobVacancy.HRBPEmail
            };
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetJobVacancyInterviewQuestions(GetInterviewEvaluationTemplateRequest request)
        {
            var task = await _taskRepository.FirstOrDefaultAsync(t => t.BpmTaskId == request.BpmTaskId, include: src => src.Include(t => t.RequestPendingOn));
            if (task == null)
                throw new EntityNotFoundException();

            var jobVacancy = await _jobVacancyRepository.FirstOrDefaultAsync(j => j.RequestOrder == request.JobVacancyRequestOrder, include:
                src => src.Include(j => j.InterviewEvaluationTemplateConfigurations));

            if (jobVacancy.InterviewEvaluationTemplateConfigurations == null)
                return GetResponse(null, null, false);

            var data = JsonConvert.DeserializeObject<GetInterviewEvaluationTemplateDto>
                (jobVacancy.InterviewEvaluationTemplateConfigurations.InterviewTempDetails);

            if(task.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner)
                data.InterviewQuestions.RemoveAll(q => q.IsTechnical);

            return GetResponse(data.InterviewQuestions);
        }

        public async Task<ServiceOutput> GetJobVacancyByRequestOrder(string requestOrder)
        {
            var jobVacancy = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestOrder, include:
                src => src.Include(ta => ta.JobStatus).Include(x => x.Request).ThenInclude(s => s.Status));
            if (jobVacancy == null)
                return GetResponse(null, "ERR_EMS_Internal_42", false);

            var data = _mapper.Map<JobVacancy, GetJobVacancyDto>(jobVacancy);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetJobVacancyById(Guid id)
        {
            var jobVacancy = await _jobVacancyRepository.FirstOrDefaultAsync(j => j.Id == id, include:
                src => src.Include(jv => jv.JobStatus).Include(jv => jv.RequestPendingOn));
            if (jobVacancy == null)
                return GetResponse(null, "ERR_EMS_Internal_42", false);

            var data = _mapper.Map<JobVacancy, GetJobVacancyDetailsDto>(jobVacancy);
            return GetResponse(data);
        }


        public async Task<ServiceOutput> GetJobVacancyApplicationsForCompansation(string jobVacancyRequestOrder)
        {
            try
            {
                var jobApplications = await _jobApplicationRepository.GetFirstJobApplication(jobVacancyRequestOrder);
                var compensationInfo = await _emsRepository.GetCompensationInfoByEmployeeId(jobApplications.EmployeeCode);
                var compensationInfoData = _mapper.Map<CompensationInfo, GetCompensationInfoDto>(compensationInfo);
                var jobVacance = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Id == jobApplications.JobVacancyId);

                CompensationJobVacancyApplicationsDto compansationData = CalculteCompansation(compensationInfoData, jobVacance, jobApplications.LocationId);
                compansationData.JobAppId = jobApplications.Id;
                compansationData.IsTotalSaleryChange = (compansationData.OldTotalSalary != compansationData.AutoTotalSalary);
                return GetResponse(compansationData);
            }
            catch (Exception ex) {
                return GetResponse(null, "ERR_INT_01", false);
            }

        }

        //public async Task<ServiceOutput> AddCompensationJobVacancyApplications(CompensationJobVacancyApplicationsSubmitRequest compensationJobVacancyApplications)
        //{

        //    var jobApplicationCompensationEntity = _mapper.Map<CompensationJobVacancyApplicationsSubmitRequest, JobApplicationCompensationData>(compensationJobVacancyApplications);
        //    _jobApplicationCompensationDataRepository.AddAsync(jobApplicationCompensationEntity);
        //    var affectedRows = await _uow.CommitAsync();

        //    return GetResponse(true);
        //}

        //public async Task<ServiceOutput> UpdateCompensationJobVacancyApplications(CompensationJobVacancyApplicationsUpdateRequest compensationJobVacancyApplications)
        //{

        //    var jobApplicationCompensationEntity = _mapper.Map<CompensationJobVacancyApplicationsUpdateRequest, JobApplicationCompensationData>(compensationJobVacancyApplications);

        //    _jobApplicationCompensationDataRepository.Update(jobApplicationCompensationEntity);

        //    var affectedRows = await _uow.CommitAsync();

        //    return GetResponse(true);
        //}

        //public async Task<ServiceOutput> GetJobVacancyApplicationsCompansationForManagerOrAfterManagerSendBack(Guid jobApplicationId)
        //{
        //    var jobApplicationCompensationDataEntity = await _jobApplicationCompensationDataRepository.FirstOrDefaultAsync(x => x.JobApplicationId == jobApplicationId);

        //    if (jobApplicationCompensationDataEntity == null)
        //        return GetResponse(null, "ERR_EMS_Internal_42", false);

        //    var jobApplicationCompensationData = _mapper.Map<JobApplicationCompensationData, JobVacancyApplicationsCompansationForManagerOrAfterManagerSendBack>(jobApplicationCompensationDataEntity);

        //    return GetResponse(jobApplicationCompensationData);
        //}

        public async Task<ServiceOutput> AddOrEditJobVacancy(JobVacacnyDataBPMModel jobVacancAddOrUpdateDto)
        {

            try
            {
                if (jobVacancAddOrUpdateDto == null)
                {
                    return GetResponse(null, "ERR_EMS_53", false);
                }
                jobVacancAddOrUpdateDto.Data.Competency = CompetencyPreaparing.PreparingCompetency(jobVacancAddOrUpdateDto.Data.CompetencyReq);
                var jobVacancData = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Code == jobVacancAddOrUpdateDto.Data.Code);
                var jobVacancAddOrUpdateEntity = _mapper.Map<JobVacancy>(jobVacancAddOrUpdateDto.Data);

                var hrbpFocalPoint = await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto
                {
                    SectorId = jobVacancAddOrUpdateEntity.SectorCode,
                    GeneralDepId = jobVacancAddOrUpdateEntity.GeneralDepartmentCode,
                    DepartmentId = jobVacancAddOrUpdateEntity.DepartmentCode,
                    DivisionId = jobVacancAddOrUpdateEntity.DevisionCode,
                    JobTitelId = PendingOn.EMSHRBusinessPartner
                });

                if (hrbpFocalPoint == null)
                    return GetResponse(null, "EMS_ERR_INT_JOB_01", false);

                jobVacancAddOrUpdateEntity.HRBCode = hrbpFocalPoint?.FocalPoint?.Id;
                jobVacancAddOrUpdateEntity.HRBPEmail = hrbpFocalPoint?.FocalPoint?.Id + _configuration["MailDomainName"];
                jobVacancAddOrUpdateEntity.HRBFullNameAr = hrbpFocalPoint?.FocalPoint?.NameAr;
                jobVacancAddOrUpdateEntity.HRBFullNameEn = hrbpFocalPoint?.FocalPoint?.NameEn;

                if (jobVacancData == null) // NEW
                {
                    jobVacancAddOrUpdateEntity.ParamAppliedDuringSmartMatchJobConfigurationsId = (await _paramAppliedDuringSmartMatchJobConfigurations.FirstOrDefaultAsync(s => s.IsDeleted == false)).Id;
                    jobVacancAddOrUpdateEntity.CreatedDate = DateTime.UtcNow;
                    await _jobVacancyRepository.AddAsync(jobVacancAddOrUpdateEntity);
                }
                else // OLD
                {
                    jobVacancAddOrUpdateEntity.Id = jobVacancData.Id;
                    jobVacancAddOrUpdateEntity.PostingStatusId = jobVacancData.PostingStatusId;
                    jobVacancAddOrUpdateEntity.PostingStatusEN = jobVacancData.PostingStatusEN;
                    jobVacancAddOrUpdateEntity.PostingStatusAR = jobVacancData.PostingStatusAR;
                    jobVacancAddOrUpdateEntity.StartDatePosting = jobVacancData.StartDatePosting;
                    jobVacancAddOrUpdateEntity.EndDatePosting = jobVacancData.EndDatePosting;
                    jobVacancAddOrUpdateEntity.Assessment = jobVacancData.Assessment;
                    jobVacancAddOrUpdateEntity.Interview = jobVacancData.Interview;
                    jobVacancAddOrUpdateEntity.InterviewPanel = jobVacancData.InterviewPanel;
                    jobVacancAddOrUpdateEntity.Recruiter = jobVacancData.Recruiter;
                    jobVacancAddOrUpdateEntity.RecruiterNameEn = jobVacancData.RecruiterNameEn;
                    jobVacancAddOrUpdateEntity.RecruiterNameAr = jobVacancData.RecruiterNameAr;
                    jobVacancAddOrUpdateEntity.ClosingDate = jobVacancData.ClosingDate;
                    jobVacancAddOrUpdateEntity.ReasonClose = jobVacancData.ReasonClose;
                    jobVacancAddOrUpdateEntity.RequestPendingOnId = jobVacancData.RequestPendingOnId;
                    jobVacancAddOrUpdateEntity.RequestStatusId = jobVacancData.RequestStatusId;
                    jobVacancAddOrUpdateEntity.RequestOrder = jobVacancData.RequestOrder;
                    jobVacancAddOrUpdateEntity.RequestId = jobVacancData.RequestId;
                    jobVacancAddOrUpdateEntity.JobStatusId = jobVacancData.JobStatusId;
                    jobVacancAddOrUpdateEntity.ScoringEngineConfigurationsId = jobVacancData.ScoringEngineConfigurationsId;
                    jobVacancAddOrUpdateEntity.TieBreakCriteriaConfigurationsId = jobVacancData.TieBreakCriteriaConfigurationsId;
                    jobVacancAddOrUpdateEntity.InterviewAssessmentWeightageConfigurationsId = jobVacancData.InterviewAssessmentWeightageConfigurationsId;
                    jobVacancAddOrUpdateEntity.GeneralSettingsConfigurationsId = jobVacancData.GeneralSettingsConfigurationsId;
                    jobVacancAddOrUpdateEntity.InterviewEvaluationTemplateConfigurationsId = jobVacancData.InterviewEvaluationTemplateConfigurationsId;
                    jobVacancAddOrUpdateEntity.ParamAppliedDuringSmartMatchJobConfigurationsId = jobVacancData.ParamAppliedDuringSmartMatchJobConfigurationsId;
                    jobVacancAddOrUpdateEntity.SmartJobMatchingNotificationsConfigurationsId = jobVacancData.SmartJobMatchingNotificationsConfigurationsId;
                    jobVacancAddOrUpdateEntity.SLARequirementsConfigurationsId = jobVacancData.SLARequirementsConfigurationsId;
                    jobVacancAddOrUpdateEntity.SecurityClearanceRequired = jobVacancData.SecurityClearanceRequired;
                    jobVacancAddOrUpdateEntity.EmploymentTypDescriptionEn = jobVacancData.EmploymentTypDescriptionEn;
                    jobVacancAddOrUpdateEntity.EmploymentTypDescriptionAr = jobVacancData.EmploymentTypDescriptionAr;
                    jobVacancAddOrUpdateEntity.DateOfRelease_More = jobVacancData.DateOfRelease_More;
                    jobVacancAddOrUpdateEntity.RemarkComment_More = jobVacancData.RemarkComment_More;
                    jobVacancAddOrUpdateEntity.LastUpdate_More = jobVacancData.LastUpdate_More;
                    jobVacancAddOrUpdateEntity.EffictiveDate = jobVacancData.EffictiveDate;
                    jobVacancAddOrUpdateEntity.EndDate = jobVacancData.EndDate;
                    jobVacancAddOrUpdateEntity.TotalYearsOfExperience = jobVacancData.TotalYearsOfExperience;
                    jobVacancAddOrUpdateEntity.ModifiedDate = DateTime.UtcNow;

                    await _jobVacancyRepository.UpdateAsync(jobVacancAddOrUpdateEntity);
                }

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                var emsRunTimeObject = new EMSLoggerModel();
                emsRunTimeObject.Model = jobVacancAddOrUpdateDto;
                emsRunTimeObject.Exception = ex;

                _logger.LogError("EMS Log Error Add Or Update Job Vacacny, BPM Integration " + JsonConvert.SerializeObject(emsRunTimeObject));
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> DeleteJobVacancy(string jobCode)
        {
            try
            {
                var jobVacancyEntity = await _jobVacancyRepository.GetAsync(s => s.Code == jobCode);

                if (jobVacancyEntity == null) return GetResponse(null,"ERR_EMS_54",false);

                _jobVacancyRepository.Delete(jobVacancyEntity);
                await _uow.CommitAsync();

                return GetResponse(true, "SUCCESS_11");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }

        #region private Mehod
        private CompensationJobVacancyApplicationsDto CalculteCompansation(GetCompensationInfoDto compensationEmpInfoData, JobVacancy jobVacance,string locatEmpCode) {
            CompensationJobVacancyApplicationsDto compansationData = new CompensationJobVacancyApplicationsDto();
            compansationData.FutureGrade = jobVacance.PayGradCode;
           
            if (compansationData.FutureGrade.ToString() != compensationEmpInfoData.Grade)
            {
                float OldBasicSalary = compensationEmpInfoData!=null? float.Parse(compensationEmpInfoData.BasicSalary):0;
                compansationData.FutureBasicSalary = GetBasicSalary(OldBasicSalary/*, jobVacance.MaximumSalary.Value, jobVacance.MinimumSalary.Value*/);
                compansationData.AutoBasicSalary = compansationData.FutureBasicSalary;
                if (compansationData.FutureBasicSalary != OldBasicSalary)
                { GetONewCompensationHousingAndTransportationForJobVacancyApp(compansationData); }
                else { GetOldCompensationHousingAndTransportationForJobVacancyApp(compensationEmpInfoData, compansationData); }
            }
            
           else {
                GetOldCompensationHousingAndTransportationForJobVacancyApp(compensationEmpInfoData, compansationData);
            }

            GetOldCompensationForJobVacancyApp(compensationEmpInfoData, compansationData);
            GetNewCompensationAlowanceChangingForJobVacancyApp(jobVacance, compansationData, locatEmpCode);

            return compansationData;
        }
        private float GetBasicSalary(float oldBasicSalary/*, float maxsalary, float minsalary*/)
        {
            float alwanseInBaasicSalary = (oldBasicSalary * ((float)10 / 100));
            float BaasicSalaryAfterlwanse = oldBasicSalary + alwanseInBaasicSalary;

            //if (BaasicSalaryAfterlwanse > maxsalary)
            //{
            //    BaasicSalaryAfterlwanse = oldBasicSalary > maxsalary ? oldBasicSalary : maxsalary;
            //}
            //if (BaasicSalaryAfterlwanse < minsalary)
            //{
            //    BaasicSalaryAfterlwanse = minsalary;
            //}

            return BaasicSalaryAfterlwanse;
        }
        private float GetTransportationAllowance(float basicSalary)
        {
            var transportationAllowanceRepo = _transportationConfigurationsRepository.Get();

            float transportationAllowance = (basicSalary * ((float)transportationAllowanceRepo.Percentage.Value / 100));
           
                if (transportationAllowance > transportationAllowanceRepo.MaxsSlary)
                {
                    transportationAllowance = transportationAllowanceRepo.MaxsSlary.Value;
                }
                if (transportationAllowance < transportationAllowanceRepo.MinSalary)
                {
                    transportationAllowance = transportationAllowanceRepo.MinSalary.Value;
                }

            return transportationAllowance;
        }
        private float GetHousingAllowance(float basicSalary)
        {
            var housingAllowanceRepo = _housingConfigurationsRepository.Get();
            float housingAllowance = (basicSalary * ((float)housingAllowanceRepo.Percentage.Value / 100));
          
                if (housingAllowance > housingAllowanceRepo.MaxsSlary)
                {
                    housingAllowance = housingAllowanceRepo.MaxsSlary.Value;
                }
                if (housingAllowance < housingAllowanceRepo.MinSalary)
                {
                    housingAllowance = housingAllowanceRepo.MinSalary.Value;
                }

            return housingAllowance;
        }
        private float GetK9(float basicSalary, JobVacancy jobVacancy)
        {
            float housingAllowance = 0;
            var k9ConfigurationsRepo = _k9ConfigurationsRepository.Get(x=>x.LocationCode== jobVacancy.LocationCode.ToString() && x.PositionCode == jobVacancy.Code.ToString());

            if (k9ConfigurationsRepo != null)
            {
                housingAllowance = (basicSalary * ((float)k9ConfigurationsRepo.Percentage.Value / 100));

                if (housingAllowance > k9ConfigurationsRepo.MaxsSlary)
                {
                    housingAllowance = k9ConfigurationsRepo.MaxsSlary.Value;
                }
                if (housingAllowance < k9ConfigurationsRepo.MinSalary)
                {
                    housingAllowance = k9ConfigurationsRepo.MinSalary.Value;
                }
            }
          
            return housingAllowance;
        }
        private float GetFieldPortAllowance(float basicSalary, JobVacancy jobVacancy)
        {
            float distantLocationAllowanc = 0;
            var fieldPortAllowanceRepo = _fieldPortAllowanceConfigurationsRepository.Get(x => x.LocationCode == jobVacancy.LocationCode.ToString() && x.PositionCode == jobVacancy.Code.ToString());

            if (fieldPortAllowanceRepo != null)
            {
                distantLocationAllowanc = (basicSalary * ((float)fieldPortAllowanceRepo.Percentage.Value / 100));

                if (distantLocationAllowanc > fieldPortAllowanceRepo.MaxsSlary)
                {
                    distantLocationAllowanc = fieldPortAllowanceRepo.MaxsSlary.Value;
                }
                if (distantLocationAllowanc < fieldPortAllowanceRepo.MinSalary)
                {
                    distantLocationAllowanc = fieldPortAllowanceRepo.MinSalary.Value;
                }
            }
           
            return distantLocationAllowanc;
        }
        private float GetDistantLocationAllowance(float basicSalary, JobVacancy jobVacancy)
        {
            float distantLocationAllowanc = 0;
            var distantLocationAllowanceRepo = _distantLocationConfigurationsRepository.Get(x => x.LocationCode == jobVacancy.LocationCode.ToString());

            if (distantLocationAllowanceRepo != null)
            {
                distantLocationAllowanc = (basicSalary * ((float)distantLocationAllowanceRepo.Percentage.Value / 100));

                if (distantLocationAllowanc > distantLocationAllowanceRepo.MaxsSlary)
                {
                    distantLocationAllowanc = distantLocationAllowanceRepo.MaxsSlary.Value;
                }
                if (distantLocationAllowanc < distantLocationAllowanceRepo.MinSalary)
                {
                    distantLocationAllowanc = distantLocationAllowanceRepo.MinSalary.Value;
                }
            }
           
            return distantLocationAllowanc;
        }
        private void GeRelocationAllowance(CompensationJobVacancyApplicationsDto compansationData, JobVacancy jobVacancy, string locatEmpCode)
        {
            float relocationAllowanc = 0;
            var relocationAllowanceRepo = _relocationConfigurationsRepository.Get(x => x.LocationCode == jobVacancy.LocationCode.ToString());

            var relocationEmp = _relocationConfigurationsRepository.Get(x => x.LocationCode == locatEmpCode);

            if (relocationAllowanceRepo != null && relocationEmp != null)
            {
                compansationData.KilosNumber = (float)CalulateKiloNumbersLocation((double)relocationAllowanceRepo.Latitude.Value, (double)relocationAllowanceRepo.Longitude.Value, (double)relocationEmp.Latitude.Value, (double)relocationEmp.Longitude.Value);
                if (compansationData.KilosNumber >= 80)
                {
                    relocationAllowanc = (compansationData.FutureBasicSalary * ((float)relocationAllowanceRepo.Percentage.Value / 100));
                    if (relocationAllowanc > relocationAllowanceRepo.MaxsSlary)
                    {
                        relocationAllowanc = relocationAllowanceRepo.MaxsSlary.Value;
                    }
                    if (relocationAllowanc < relocationAllowanceRepo.MinSalary)
                    {
                        relocationAllowanc = relocationAllowanceRepo.MinSalary.Value;
                    }
                }

            }

            compansationData.FutureReaLocationAllowance= relocationAllowanc;
        }
        private void GetOldCompensationForJobVacancyApp(GetCompensationInfoDto compensationEmpInfoData, CompensationJobVacancyApplicationsDto compansationData)
        {
            //CompensationJobVacancyApplicationsDto compansationData = new CompensationJobVacancyApplicationsDto();
            //compansationData.FutureBasicSalary =float.Parse( compensationEmpInfoData.BasicSalary);
            //compansationData.FutureHousingAllowance = float.Parse(compensationEmpInfoData.HousingAllowance);
            //compansationData.FutureTransportationAllowance = float.Parse(compensationEmpInfoData.TransportationAllowance);
            //compansationData.FutureK9 = float.Parse(compensationEmpInfoData.K_9);
            //compansationData.FutureFieldPortAllowance = float.Parse(compensationEmpInfoData.FieldPortAllowance);
            //compansationData.FutureDistantLocationAllowance = float.Parse(compensationEmpInfoData.DistantLocationAllowance);
            //compansationData.FutureReaLocationAllowance = 0;
            //compansationData.FutureTotalSalary = float.Parse(compensationEmpInfoData.TotalSalary);
            //compansationData.OldGrade = int.Parse(compensationEmpInfoData.Grade);
            //compansationData.KilosNumber = 0;
            if (compensationEmpInfoData != null)
            {
                compansationData.OldBasicSalary = float.Parse(compensationEmpInfoData.BasicSalary);
                compansationData.OldHousingAllowance = float.Parse(compensationEmpInfoData.HousingAllowance);
                compansationData.OldTransportationAllowance = float.Parse(compensationEmpInfoData.TransportationAllowance);
                compansationData.OldK9 = float.Parse(compensationEmpInfoData.K_9);
                compansationData.OldFieldPortAllowance = float.Parse(compensationEmpInfoData.FieldPortAllowance);
                compansationData.OldDistantLocationAllowance = float.Parse(compensationEmpInfoData.DistantLocationAllowance);
                compansationData.OldReaLocationAllowance = 0;
                compansationData.OldTotalSalary = float.Parse(compensationEmpInfoData.TotalSalary);
                compansationData.OldGrade = compensationEmpInfoData.Grade;
            }
            //return compansationData;

        }
        private void GetNewCompensationAlowanceChangingForJobVacancyApp(JobVacancy jobVacancy, CompensationJobVacancyApplicationsDto compansationData, string locatEmpCode)
        {
            compansationData.FutureK9 = GetK9(compansationData.FutureBasicSalary,  jobVacancy);
            compansationData.FutureFieldPortAllowance = GetFieldPortAllowance(compansationData.FutureBasicSalary, jobVacancy);
            compansationData.FutureDistantLocationAllowance = GetDistantLocationAllowance(compansationData.FutureBasicSalary, jobVacancy);
            GeRelocationAllowance(compansationData, jobVacancy, locatEmpCode);
            compansationData.FutureTotalSalary = (compansationData.FutureBasicSalary + compansationData.FutureHousingAllowance + compansationData.FutureTransportationAllowance+ compansationData.FutureK9 + compansationData.FutureFieldPortAllowance + compansationData.FutureDistantLocationAllowance + compansationData.FutureReaLocationAllowance);
          //  compansationData.KilosNumber = 0;
            compansationData.AutoK9 = compansationData.FutureK9;
            compansationData.AutoFieldPortAllowance = compansationData.FutureFieldPortAllowance;
            compansationData.AutoDistantLocationAllowance = compansationData.FutureDistantLocationAllowance;
            compansationData.AutoReaLocationAllowance = compansationData.FutureReaLocationAllowance;
            compansationData.AutoTotalSalary = compansationData.FutureTotalSalary;
        }
        private void GetOldCompensationHousingAndTransportationForJobVacancyApp(GetCompensationInfoDto compensationEmpInfoData, CompensationJobVacancyApplicationsDto compansationData) {
            compansationData.FutureHousingAllowance = float.Parse(compensationEmpInfoData.HousingAllowance);
            compansationData.FutureTransportationAllowance = float.Parse(compensationEmpInfoData.TransportationAllowance);
            compansationData.AutoHousingAllowance = compansationData.FutureHousingAllowance;
            compansationData.AutoTransportationAllowance = compansationData.FutureTransportationAllowance;
            compansationData.FutureBasicSalary = compansationData.AutoBasicSalary = float.Parse(compensationEmpInfoData.BasicSalary);
        }
        private void GetONewCompensationHousingAndTransportationForJobVacancyApp(CompensationJobVacancyApplicationsDto compansationData)
        {
            compansationData.FutureHousingAllowance = GetHousingAllowance(compansationData.FutureBasicSalary);
            compansationData.FutureTransportationAllowance = GetTransportationAllowance(compansationData.FutureBasicSalary);
            compansationData.AutoHousingAllowance = compansationData.FutureHousingAllowance;
            compansationData.AutoTransportationAllowance = compansationData.FutureTransportationAllowance;
        }
        private double CalulateKiloNumbersLocation(double lat1, double lon1, double lat2, double lon2)
        {
            double dist = 0;

            if ((lat1 == lat2) && (lon1 == lon2))
            {
                return 0;
            }
           
                double theta = lon1 - lon2;
                 dist = Math.Sin(deg2rad(lat1)) * Math.Sin(deg2rad(lat2)) + Math.Cos(deg2rad(lat1)) * Math.Cos(deg2rad(lat2)) * Math.Cos(deg2rad(theta));
                dist = Math.Acos(dist);
                dist = rad2deg(dist);
                dist = dist * 60 * 1.1515; //for calculate distance
            dist = dist * 1.609344;//for calculate distance by Kilo Numbers

            return dist;
        }
        private double deg2rad(double deg)
        {
            return (deg * Math.PI / 180.0);
        }
        private double rad2deg(double rad)
        {
            return (rad / Math.PI * 180.0);
        }

        #endregion

        public async Task<ServiceOutput> BpmJobVacancySchedular()
        {
            var AllEndPostingJob = await _jobVacancyRepository.GetAllAsync(x => x.EndDatePosting.Value.Date < DateTime.Now.Date && x.RequestPendingOnId == new Guid("DD728325-6045-4D8C-A5D9-F4DED45028F2"));
            foreach (var item in AllEndPostingJob)
            {
                var task = await _taskRepository.FirstOrDefaultAsync(a => a.RequestId == item.RequestId && !a.IsCompleted);
                if (task == null)
                    continue;

                var completeTaskBody = new CompleteTaskBody
                {
                    TaskId = task.BpmTaskId,
                    ProcessId = task.BpmProcessId.ToString(),
                    ActionType = "Complete",
                    UserAction = "APPROVE",
                    AssignTo = "",
                    CompletedBy = null,
                    NextApproval = String.Empty,
                    UserComment = String.Empty,
                    payload = null
                };
                var bpmResult = await _bpmRepository.CompleteTask(completeTaskBody, item.RequestOrder, null);
                if (bpmResult)
                {
                    task.IsCompleted = true;
                    task.CompletionDate = DateTime.UtcNow;
                    await _taskRepository.UpdateAsync(task);
                    await _uow.CommitAsync();
                }
            }
            return GetResponse(true, "Success");
        }
    }
}
