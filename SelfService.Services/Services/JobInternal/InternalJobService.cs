using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.JobInternal;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;
using SelfService.Services.Services.JobInternal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Helpers.Regex;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Services.Helpers.EMS.CompetencyPreaparing;

namespace SelfService.Services.Services.JobInternal
{
    public class InternalJobService : ServiceResponse, IInternalJobService
    {

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IConfiguration _configuration;
        private readonly IDelegationsRepository _delegationsRepository;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public InternalJobService(IMapper mapper, IUnitOfWork uow, IConfiguration configuration, IDelegationsRepository delegationsRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _uow = uow;
            _configuration = configuration;
            _delegationsRepository = delegationsRepository;
            _mapper = mapper;
            _jobVacancyRepository = _uow.GetRepository<IJobVacancyRepository>();
            _empProfileRepository = empProfileRepository;
        }


        public async Task<ServiceOutput> GetAllJobVacancies(JobVacencyFilterRequest filter)
        {
            var emp = _empProfileRepository.Get(x=>x.EmployeeEmail== filter.UserEmail);

            var MyJobdata = new List<JobVacancyListDto>();

            var MyJob = await _jobVacancyRepository.FindPagedAsync(x =>

            (filter.YearExperienceFrom == null || x.Yearsofexperience >= filter.YearExperienceFrom) &&
              (filter.YearExperienceFrom == null || filter.YearExperienceTo == null || x.Yearsofexperience <= filter.YearExperienceTo) &&
               (filter.DatePostfrom == null || (x.StartDatePosting >= filter.DatePostfrom)) &&
                (filter.DatePostfrom == null || filter.DatePostTo == null || (x.StartDatePosting <= filter.DatePostTo)) &&
                 (filter.DateRelaseFrom == null || (x.Request != null && x.Request.CreatedDate >= filter.DateRelaseFrom)) &&
                (filter.DateRelaseFrom == null || filter.DateRelaseTo == null || (x.Request != null && x.Request.CreatedDate <= filter.DateRelaseTo))
                //&& (filter.EducationList == null || !filter.EducationList.Any() || filter.EducationList.Select(x => x.Id).Contains(x.EducationLevelId))
                && x.RequestStatusId != (int)Status.Closed && x.ToBeRecruited.Value
                &&(
                (x.SectorCode!=null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

                ((x.GeneralDepartmentCode!=null && emp.GeneralDepartmentCode!=null && x.GeneralDepartmentCode==emp.GeneralDepartmentCode) ||
                (x.GeneralDepartmentCode==null && emp.GeneralDepartmentCode==null)||
                (x.GeneralDepartmentCode!=null && emp.GeneralDepartmentCode==null)) &&  //end general department conditions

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

                ) ,
           include:
                src => src.Include(ta => ta.Request)
                    .Include(ta => ta.RequestStatus),
           skip: (int)filter.Skip, take: (int)filter.Take == 0 ? 10 : (int)filter.Take);

            MyJobdata = _mapper.Map<List<JobVacancy>, List<JobVacancyListDto>>(MyJob.Item2.ToList());

            if (MyJobdata == null)
                return GetResponse(null, null, false);


            return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });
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

                (filter.YearexperienceFrom == null || x.Yearsofexperience >= filter.YearexperienceFrom) &&
                (filter.YearexperienceFrom == null || filter.YearexperienceTo == null || x.Yearsofexperience <= filter.YearexperienceTo) &&
                (filter.DateRelaseFrom == null || (x.Request != null && x.Request.CreatedDate.Date >= filter.DateRelaseFrom.Value.Date)) &&
                (filter.DateRelaseFrom == null || filter.DateRelaseTo == null || (x.Request != null && x.Request.CreatedDate.Date <= filter.DateRelaseTo.Value.Date)) &&
               // (filter.EducationList == null || !filter.EducationList.Any() || filter.EducationList.Select(x => x.Id).Contains(x.EducationLevelId)) &&
                (filter.JobTitleList == null || !filter.JobTitleList.Any() || filter.JobTitleList.Select(x => x.Id).Contains(x.JobTitleCode)) &&
                (!filter.MatchStatus == false) &&
                (x.RequestStatusId == (int)Status.InProgress) &&
                (x.StartDatePosting <= DateTime.Now && DateTime.Now < x.EndDatePosting),
                //(filter.MyApplication == false || (x.RequestId != null && x.Request.CreatedByEmail == userEmail)),
                include:
                src => src.Include(ta => ta.Request)
                    .Include(ta => ta.RequestStatus)
                    .Include(ta => ta.EmployeesJobVacancies),
                    skip: (int)filter.Skip, take: (int)filter.Take
                    );


            //MyJobdata = MyJob.Item2.Select(x => new EmployeeJobVacancyListDto
            //{
            //    Code = x.Code,
            //    id = x.Id,
            //    dateRelase = x.Request.CreatedDate,
            //    sectorAr = x.SectorAR,
            //    sectorEn = x.SectorEN,
            //    jobfamilyAr = x.JobfamilyAR,
            //    jobfamilyEn = x.JobfamilyEN,
            //    jobTitleAr = x.JobTitleAR,
            //    jobTitleEn = x.JobTitleEN,
            //    Yearsofexperience = x.Yearsofexperience,
            //    RequestStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "EN".ToString().ToLower() ? x.RequestStatus.NameEn : x.RequestStatus.NameAr,
            //    StatusCode = x.RequestStatus.StatusCode,
            //    matchStatus = (bool)x.EmployeesJobVacancies.FirstOrDefault(v => v.EmployeeEmail == userEmail).IsMatching
            //}).ToList();
            MyJobdata = _mapper.Map<List<JobVacancy>, List<EmployeeJobVacancyListDto>>(MyJob.Item2.ToList());


            if (MyJobdata == null)
                return GetResponse(null, null, false);


            return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });
        }

        public async Task<ServiceOutput> GetJobVacancyInterviewPanel(string requestOrder)
        {
            var jobVacancy = await _jobVacancyRepository.GetAsync(c => c.RequestOrder == requestOrder);
            if (jobVacancy == null)
                return GetResponse(null, "ERR_Internal_23", false);

            var data = new GetInterviewPanelDto
            {
                CommitteeUsernames = jobVacancy.InterviewPanel.Split(',').ToList(),
                HRUsername = Regex.GetUserId(jobVacancy.HRBPEmail)
            };
            data.CommitteeUsernames.ForEach(c => c = Regex.GetUserId(c));
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetJobVacancyInterviewQuestions(string requestOrder, string userEmail)
        {
            var jobVacancy = await _jobVacancyRepository.GetAsync(j => j.RequestOrder == requestOrder,
                j => j.InterviewEvaluationTemplateConfigurations);

            if (jobVacancy.InterviewEvaluationTemplateConfigurations == null)
                return GetResponse(null, null, false);

            var data = JsonConvert.DeserializeObject<GetInterviewEvaluationTemplateDto>
                (jobVacancy.InterviewEvaluationTemplateConfigurations.InterviewTempDetails);

            var usersDelegate = (await _delegationsRepository.GetDelegatesUser(userEmail))
                .Select(d => Regex.GetUserId(d.DelegateFrom)).ToList();
            if (jobVacancy.HRBPEmail == userEmail || usersDelegate.Contains(jobVacancy.HRBPEmail))
                data.InterviewQuestions.RemoveAll(q => q.IsTechnical);

            return GetResponse(data.InterviewQuestions);
        }

        public async Task<ServiceOutput> GetJobVacancyByRequestOrder(string requestOrder)
        {
            var jobVacancy = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestOrder, include:
                src => src.Include(ta => ta.JobStatus));
            if (jobVacancy == null)
                return GetResponse(null, "ERR_EMS_Internal_42", false);

            var data = _mapper.Map<JobVacancy, GetJobVacancyDto>(jobVacancy);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> AddOrEditJobVacancy(JobVacancyAddOrUpdateDto jobVacancAddOrUpdateDto)
        {

            try {
                if (jobVacancAddOrUpdateDto == null)
                {
                    return GetResponse(null, "ERR_EMS_53", false);
                }
                jobVacancAddOrUpdateDto.Competency = CompetencyPreaparing.PreparingCompetency(jobVacancAddOrUpdateDto.CompetencyReq);
                var jobVacancData =await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Code == jobVacancAddOrUpdateDto.Code);
                var jobVacancAddOrUpdateEntity = _mapper.Map<JobVacancy>(jobVacancAddOrUpdateDto);

                if (jobVacancData == null)
                {
                    await _jobVacancyRepository.AddAsync(jobVacancAddOrUpdateEntity);
                }
                else
                {
                    jobVacancAddOrUpdateEntity.Id = jobVacancData.Id;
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
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> DeleteJobVacancy(string jobCode)
        {
            try
            {
                var jobVacancyEntity = await _jobVacancyRepository.GetAsync(s => s.Code == jobCode);

                if (jobVacancyEntity == null) return GetResponse(false, "ERR_EMS_54");

                _jobVacancyRepository.Delete(jobVacancyEntity);
                await _uow.CommitAsync();

                return GetResponse(true, "SUCCESS_11");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }


    }
}
