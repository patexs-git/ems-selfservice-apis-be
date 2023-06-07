using AutoMapper;
using SelfService.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Helpers;
using System.Linq;
using Youxel.BaseServices;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService.Dto;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.TotalNumOfAppRejectedByCurrentManagerService
{
    public class TotalNumOfAppRejectedByCurrentManagerService : ServiceResponse ,ITotalNumOfAppRejectedByCurrentManagerService
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;


        public TotalNumOfAppRejectedByCurrentManagerService(IJobApplicationRepository jobApplicationRepository, IMapper mapper)
        {

            _jobApplicationRepository = jobApplicationRepository;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
        }


        public async Task<ServiceOutput> GetTotalNumOfAppRejectedByCurrentManager(GetFilterTotalNumOfRejectedAppByCurrentManagerRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterTotalNumOfRejectedAppByCurrentManagerResponse>();

                var MyJob = await _jobApplicationRepository.FindPagedAsync(x => (filter.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= filter.ApplicationDateFrom.Value.Date)) &&
                    (filter.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= filter.ApplicationDateTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.JobVacancy.JobTitleId)) &&
                    (filter.SectorList == null || !filter.SectorList.Any() || filter.SectorList.Select(x => x.Id).Contains(x.JobVacancy.SectorId)) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.DIRECTMANAGER) &&
                    (string.IsNullOrEmpty(filter.Search) || x.JobVacancy.JobTitleEN.Contains(filter.Search)
                     || x.JobVacancy.JobTitleAR.Contains(filter.Search)
                     || x.JobVacancy.Code.Contains(filter.Search)
                     || x.JobVacancy.SectorAR.Contains(filter.Search)
                     || x.JobVacancy.SectorEN.Contains(filter.Search)

                     || x.JobVacancy.LocationAR.Contains(filter.Search)
                     || x.JobVacancy.LocationEN.Contains(filter.Search)

                     || x.EmployeeProfile.EmployeeCode.Contains(filter.Search)
                     || x.EmployeeProfile.EmployeeNameEn.Contains(filter.Search)
                     || x.EmployeeProfile.EmployeeNameAr.Contains(filter.Search)
                     || x.EmployeeProfile.LocationAr.Contains(filter.Search)
                     || x.EmployeeProfile.LocationEn.Contains(filter.Search)
                     || x.EmployeeProfile.SectorAR.Contains(filter.Search)
                     || x.EmployeeProfile.SectorEN.Contains(filter.Search)
                     || x.RejectedByNameAr.Contains(filter.Search)
                     || x.RejectedByNameEn.Contains(filter.Search)),
                include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile)
                .Include(ta => ta.RequestPendingOn),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                MyJobdata = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<GetFilterTotalNumOfRejectedAppByCurrentManagerResponse>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });


            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportTotalNumOfAppRejectedByCurrentManager(ExcelTotalNumOfRejectedAppByCurrentManagerRequest filter)
        {
            try
            {
                var MyJobdata = new List<List<ExcelTotalNumOfRejectedAppByCurrentManagerResponse>>();

                var MyJob = await _jobApplicationRepository.FindAllAsync(x => (filter.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= filter.ApplicationDateFrom.Value.Date)) &&
                   (filter.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= filter.ApplicationDateTo.Value.Date)) &&
                   (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.JobVacancy.JobTitleId.Value)) &&
                   (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.JobVacancy.LocationId.Value)) &&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Rejected && x.RequestPendingOn.PendingOnCode == SelfService.Domain.Enum.PendingOn.DIRECTMANAGER),
                   include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobApplication = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<ExcelTotalNumOfRejectedAppByCurrentManagerResponse>>(MyJob.ToList());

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
