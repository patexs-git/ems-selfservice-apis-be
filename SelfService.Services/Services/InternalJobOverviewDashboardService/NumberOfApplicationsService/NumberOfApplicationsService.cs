using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto;
using ServiceStack;
using ServiceStack.Script;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService
{
    public class NumberOfApplicationsService : ServiceResponse,INumberOfApplicationsService
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;


        public NumberOfApplicationsService(IJobApplicationRepository jobApplicationRepository, IMapper mapper)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
        }


        public async Task<ServiceOutput> GetNumberOfApplications(GetFilterNumberOfApplicationsRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterNumberOfApplicationsResponse>();

                var MyJob = await _jobApplicationRepository.FindPagedAsync(x => (filter.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= filter.ApplicationDateFrom.Value.Date)) &&
                    (filter.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= filter.ApplicationDateTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.JobVacancy.Code)) &&
                    (filter.SectorLst == null || !filter.SectorLst.Any() || filter.SectorLst.Select(x => x.Id).Contains(x.JobVacancy.SectorCode)) &&
                    (filter.Status == null || (x.JobVacancy.RequestStatusId == filter.Status)) &&
                    (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                    (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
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
                     || x.EmployeeProfile.SectorEN.Contains(filter.Search)),
                include:
                src => src.Include(ta => ta.Request)
              //  .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                var Response = MyJob.Item2.Select(x => new GetFilterNumberOfApplicationsResponse
                {
                    id = x.Id,
                    VacancyId = x.JobVacancyId,
                    Code = x.RequestOrder,
                    JobTitleAR = x.JobVacancy.JobTitleAR,
                    JobTitleEN = x.JobVacancy.JobTitleEN,
                    SectorAR = x.JobVacancy.SectorAR,
                    SectorEN = x.JobVacancy.SectorEN,
                    LocationAR = x.JobVacancy.LocationAR,
                    LocationEN = x.JobVacancy.LocationEN,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeNameAr = x.EmployeeNameAr,
                    EmployeeNameEn = x.EmployeeNameEn,
                    CurrentSectorAr = x.SectorAr,
                    CurrenSectorEn = x.SectorEn,
                    CurrentLocationAr = x.LocationAr,
                    CurrentLocationEn = x.LocationEn,
                    JobVacEndingPostingDate = x.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy"),
                    JobAppCreatedDate = x.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy"),
                    StatusId = x.JobVacancy.RequestStatusId,
                    StatusCode = x.JobVacancy.RequestStatus.StatusCode,
                    StatusAr = x.JobVacancy.RequestStatus.NameAr,
                    StatusEn = x.JobVacancy.RequestStatus.NameEn,
                    
                }).ToList();

                //MyJobdata = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<GetFilterNumberOfApplicationsResponse>>(MyJob.Item2.ToList());

                if (Response == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = Response });


             }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportAllNumberOfApplications(ExcelNumberOfApplicationsRequest filter)
        {
            try
            {

                var MyJob = await _jobApplicationRepository.FindAllAsync(x =>(filter.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= filter.ApplicationDateFrom.Value.Date)) &&
                   (filter.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= filter.ApplicationDateTo.Value.Date)) &&
                   (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.JobVacancy.Code)) &&
                   (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.JobVacancy.LocationCode)),
            include:
                src => src.Include(ta => ta.Request)
                 
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobapplication = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<ExcelNumberOfApplicationsResponse>>(MyJob.ToList());
               

                if (jobapplication.Count() > 0)
                {
                    
                    return GetResponse(jobapplication);
                }
                return GetResponse(null, "ERR_EMS_Internal_47", false);

            }

            catch (Exception)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> CustomExportAllNumberOfApplications(CustomExcelNumberOfApplicationsRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = OverviewDashboardCustomData.GetAppNumberCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();

                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();

                var data = await _jobApplicationRepository.CustomAppNumberExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    OverviewDashboardCustomData.GetNumOfAppCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    OverviewDashboardCustomData.GetNumOfAppCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();
                if (data == null || data.Count == 0)
                {
                    return GetResponse(null, "ERR_EMS_50", false);
                }
                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "NumberOfApplication", header.ToArray(), colNamesLst.ToArray());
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
