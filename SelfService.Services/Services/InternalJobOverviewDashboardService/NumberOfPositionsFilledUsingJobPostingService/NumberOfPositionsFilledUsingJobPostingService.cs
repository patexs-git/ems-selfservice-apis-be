using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.BaseServices;
using Microsoft.EntityFrameworkCore;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService
{
    public class NumberOfPositionsFilledUsingJobPostingService : ServiceResponse , INumberOfPositionsFilledUsingJobPostingService
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;


        public NumberOfPositionsFilledUsingJobPostingService( IJobApplicationRepository jobApplicationRepository, IMapper mapper)
        {
            
            _jobApplicationRepository = jobApplicationRepository;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
        }


        public async Task<ServiceOutput> GetNumberOfPositionsFilledUsingJobPosting(GetFilterPositionsFilledUsingJobPostingRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterPositionsFilledUsingJobPostingResponse>();

                var MyJob = await _jobApplicationRepository.FindPagedAsync(x => (filter.EffectiveDateFrom == null || (x.CreatedDate.Value.Date >= filter.EffectiveDateFrom.Value.Date)) &&
                    (filter.EffectiveDateTo == null || (x.CreatedDate.Value.Date <= filter.EffectiveDateTo.Value.Date)) &&//change effictive date to effctive date
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.JobVacancy.JobTitleId)) &&
                    (filter.SectorList == null || !filter.SectorList.Any() || filter.SectorList.Select(x => x.Id).Contains(x.JobVacancy.SectorId)) &&
                    (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed) &&
                    (string.IsNullOrEmpty(filter.Search) || x.JobVacancy.JobTitleEN.Contains(filter.Search)
                     || x.JobVacancy.JobTitleAR.Contains(filter.Search)
                     || x.JobVacancy.Code.Contains(filter.Search)
                     || x.JobVacancy.SectorAR.Contains(filter.Search)
                     || x.JobVacancy.SectorEN.Contains(filter.Search)

                     || x.JobVacancy.LocationAR.Contains(filter.Search)
                     || x.JobVacancy.LocationEN.Contains(filter.Search)

                     || x.JobVacancy.DepartmentAR.Contains(filter.Search)
                     || x.JobVacancy.DepartmentEN.Contains(filter.Search)
                     || x.JobVacancy.GeneralDepartmentAR.Contains(filter.Search)
                     || x.JobVacancy.GeneralDepartmentEN.Contains(filter.Search)

                     || x.EmployeeProfile.EmployeeCode.Contains(filter.Search)
                     || x.EmployeeProfile.EmployeeNameEn.Contains(filter.Search)
                     || x.EmployeeProfile.EmployeeNameAr.Contains(filter.Search)
                     || x.EmployeeProfile.PreviousLocationAR.Contains(filter.Search)
                     || x.EmployeeProfile.PreviousLocationEN.Contains(filter.Search)
                     || x.EmployeeProfile.PreviousPositionAR.Contains(filter.Search)
                     || x.EmployeeProfile.PreviousPositionEN.Contains(filter.Search)
                     || x.EmployeeProfile.PreviousSectorAR.Contains(filter.Search)
                     || x.EmployeeProfile.PreviousSectorEN.Contains(filter.Search)),
                include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v=>v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                MyJobdata = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<GetFilterPositionsFilledUsingJobPostingResponse>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });


            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportAllNumberOfPositionsFilledUsingJobPosting(ExcelPositionsFilledUsingJobPostingRequest filter)
        {
            try
            {
                var MyJobdata = new List<List<ExcelPositionsFilledUsingJobPostingResponse>>();

                var MyJob = await _jobApplicationRepository.FindAllAsync(x => (filter.EffectiveDateFrom == null || (x.CreatedDate.Value.Date >= filter.EffectiveDateFrom.Value.Date)) &&
                   (filter.EffectiveDateTo == null || (x.CreatedDate.Value.Date <= filter.EffectiveDateTo.Value.Date)) &&//change effctive date to close date
                   (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.JobVacancy.JobTitleId.Value)) &&
                   (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.JobVacancy.LocationId.Value))&&
                   (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed) ,
                   include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobApplication = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<ExcelPositionsFilledUsingJobPostingResponse>>(MyJob.ToList());

                MyJobdata.Add(jobApplication);

                if (MyJobdata[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(MyJobdata, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                }
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            }

            catch (Exception)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }
    }
}
