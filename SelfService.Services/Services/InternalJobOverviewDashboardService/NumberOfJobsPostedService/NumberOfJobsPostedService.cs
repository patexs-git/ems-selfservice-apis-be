using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using SelfService.Entities.Entities;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService
{
    public class NumberOfJobsPostedService : ServiceResponse , INumberOfJobsPostedService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly Language _language;


        public NumberOfJobsPostedService(IJobVacancyRepository jobVacancyRepository
          , IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _jobVacancyRepository = jobVacancyRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
        }


        public async Task<ServiceOutput> GetNumberOfPostedJobs(GetFilterNumberOfJobsPostedRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterNumberOfJobsPostedResponse>();

                var MyJob = await _jobVacancyRepository.FindPagedAsync(x => 
                    (filter.StartDatePostingFrom == null || (x.StartDatePosting.HasValue && x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                    (filter.StartDatePostingTo == null || (x.StartDatePosting.HasValue && x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                    (filter.EndDatePostingFrom == null || (x.EndDatePosting.HasValue && x.EndDatePosting.Value.Date >= filter.EndDatePostingFrom.Value.Date)) &&
                    (filter.EndDatePostingTo == null || (x.EndDatePosting.HasValue && x.EndDatePosting.Value.Date <= filter.EndDatePostingTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.Code)) &&
                    (filter.SectorList == null || !filter.SectorList.Any() || filter.SectorList.Select(x => x.Id).Contains(x.SectorCode)) &&
                    (filter.Status == null || filter.Status == null) &&
                    (filter.Status == null ?
                    (x.RequestStatusId == (int?)Domain.Enum.Status.InProgress || x.RequestStatusId == (int?)Domain.Enum.Status.Completed || x.RequestStatusId == (int?)Domain.Enum.Status.Closed) :
                    (x.RequestStatusId == filter.Status)) &&
                    (string.IsNullOrEmpty(filter.Search) || x.JobTitleEN.Contains(filter.Search)
                     || x.JobTitleAR.Contains(filter.Search)
                     || x.SectorAR.Contains(filter.Search)
                     || x.SectorEN.Contains(filter.Search)

                     || x.LocationAR.Contains(filter.Search)
                     || x.LocationEN.Contains(filter.Search)

                     || x.DepartmentAR.Contains(filter.Search)
                     || x.DepartmentEN.Contains(filter.Search)
                     || x.GeneralDepartmentAR.Contains(filter.Search)
                     || x.GeneralDepartmentEN.Contains(filter.Search)

                     || x.PostingStatusAR.Contains(filter.Search)
                     || x.PostingStatusEN.Contains(filter.Search)
                     || x.HRBPEmail.Contains(filter.Search)
                     || x.Code.Contains(filter.Search)),
                include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                MyJobdata = _mapper.Map<List<JobVacancy>, List<GetFilterNumberOfJobsPostedResponse>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });


            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportAllNumberOfPostedJobs(ExcelNumberOfJobsPostedRequest filter)
        {
            try
            {

                var MyJob = await _jobVacancyRepository.FindAllAsync(x => 
                    (filter.StartDatePostingFrom == null || (x.StartDatePosting.HasValue && x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                    (filter.StartDatePostingTo == null || (x.StartDatePosting.HasValue && x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                    (filter.EndDatePostingFrom == null || (x.EndDatePosting.HasValue && x.EndDatePosting.Value.Date >= filter.EndDatePostingFrom.Value.Date)) &&
                    (filter.EndDatePostingTo == null || (x.EndDatePosting.HasValue && x.EndDatePosting.Value.Date <= filter.EndDatePostingTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.Code)) &&
                    (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.LocationCode))&&
                    (x.RequestStatusId == (int?)Domain.Enum.Status.InProgress || x.RequestStatusId == (int?)Domain.Enum.Status.Completed || x.RequestStatusId == (int?)Domain.Enum.Status.Closed) ,
                include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobapplication = _mapper.Map<List<JobVacancy>, List<ExcelNumberOfJobsPostedResponse>>(MyJob.ToList());

                if (jobapplication.Count() > 0)
                {
                    return GetResponse(jobapplication);
                }
                return GetResponse(null, "ERR_EMS_Internal_47", false);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_Internal_47", false);
            }
        }
        public async Task<ServiceOutput> CustomExportAllNumberOfPostedJobs(CustomExcelNumberOfPostedJobsRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = OverviewDashboardCustomData.GetNumberOfPostedJobsCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();

                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();

                var data = await _jobVacancyRepository.CustomNumberOfPostedJobsExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    OverviewDashboardCustomData.GetNumberOfPostedJobsCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    OverviewDashboardCustomData.GetNumberOfPostedJobsCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                if (data == null || data.Count == 0)
                {
                    return GetResponse(null, "ERR_EMS_50", false);
                }

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "NumberOfPostedJobs", header.ToArray(), colNamesLst.ToArray());
                if (requestsExcelSheet != null)
                {
                    return GetResponse(requestsExcelSheet);
                }

                return GetResponse(null, "ERR_EMS_50", false);
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

    }
}
