using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard;
using SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService
{
    public class AverageTimeOfClosingPositionsService : ServiceResponse, IAverageTimeOfClosingPositionsService
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;

        public AverageTimeOfClosingPositionsService(IMapper mapper,IJobApplicationRepository jobApplicationRepository)
        {
            _mapper = mapper;
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
           ? Language.En
           : Language.Ar;
        }

        public async Task<ServiceOutput> GetAverageTimeOfClosingPositions(GetFilterAverageTimeOfClosingPositionsRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterAverageTimeOfClosingPositionsResponse>();

                var MyJob = await _jobApplicationRepository.FindPagedAsync(x => (filter.ClosingDateFrom == null || (x.JobVacancy.ClosingDate.Value.Date >= filter.ClosingDateFrom.Value.Date)) &&
                    (filter.ClosingDateTo == null || (x.JobVacancy.ClosingDate.Value.Date <= filter.ClosingDateTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.JobVacancy.JobTitleCode)) &&
                    (filter.SectorList == null || !filter.SectorList.Any() || filter.SectorList.Select(x => x.Id).Contains(x.JobVacancy.SectorCode))&&
                   // (!(bool)filter.IsOpen )&&
                    (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed || x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed) &&
                    (filter.IsOpen == null || !(bool)filter.IsOpen && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || (bool)filter.IsOpen && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
                    (filter.StartDatePostingFrom == null || (x.JobVacancy.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                    (filter.StartDatePostingTo == null || (x.JobVacancy.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date)) &&
                    (string.IsNullOrEmpty( filter.Search ) || x.JobVacancy.JobTitleEN.Contains(filter.Search)
                     || x.JobVacancy.JobTitleAR.Contains(filter.Search)
                     || x.JobVacancy.Code.Contains(filter.Search)
                     || x.JobVacancy.SectorAR.Contains(filter.Search)
                     || x.JobVacancy.SectorEN.Contains(filter.Search)

                     || x.JobVacancy.LocationAR.Contains(filter.Search)
                     || x.JobVacancy.LocationEN.Contains(filter.Search)

                     || x.JobVacancy.DepartmentAR.Contains(filter.Search)
                     || x.JobVacancy.DepartmentEN.Contains(filter.Search)
                     || x.JobVacancy.GeneralDepartmentAR.Contains(filter.Search)
                     || x.JobVacancy.GeneralDepartmentEN.Contains(filter.Search)),
                include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.Request),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                MyJobdata = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<GetFilterAverageTimeOfClosingPositionsResponse>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });


            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportAllAverageTimeOfClosingPositions(ExcelAverageTimeOfClosingPositionsRequest filter)
        {
            try
            {
                var MyJobdata = new List<List<ExcelAverageTimeOfClosingPositionsResponse>>();

                var MyJob = await _jobApplicationRepository.FindAllAsync(x => (filter.ClosingDateFrom == null || (x.JobVacancy.ClosingDate.Value.Date >= filter.ClosingDateFrom.Value.Date)) &&
                   (filter.ClosingDateTo == null || (x.JobVacancy.ClosingDate.Value.Date <= filter.ClosingDateTo.Value.Date)) &&
                   (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.JobVacancy.JobTitleCode)) &&
                   (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.JobVacancy.LocationCode)) &&
                    (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed || x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Completed),
                 include:
                 src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.Request),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobapplication = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<ExcelAverageTimeOfClosingPositionsResponse>>(MyJob.ToList());

                MyJobdata.Add(jobapplication);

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

        public async Task<ServiceOutput> CustomExportAverageTimeOfClosingPositions(CustomExcelAverageTimeOfClosingPositionsRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = OverviewDashboardCustomData.GetAverageTimeOfClosingPositionsCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                var data = await _jobApplicationRepository.CustomAverageTimeOfClosingPositionsExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    OverviewDashboardCustomData.GetAverageTimeOfClosingPositionsCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    OverviewDashboardCustomData.GetAverageTimeOfClosingPositionsCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "AverageTimeOfClosingPositions", header.ToArray(), colNamesLst.ToArray());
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
