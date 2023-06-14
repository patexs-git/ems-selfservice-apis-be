using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService.Dto;
using SelfService.Entities.Entities;
using Youxel.BaseServices;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard;
using ServiceStack;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsClosedWithoutFilledService
{
    public class NumberOfPositionsClosedWithoutFilledService : ServiceResponse , INumberOfPositionsClosedWithoutFilledService
    {

        private readonly IMapper _mapper;
        private readonly IJobVacancyRepository _jobVacancyRepository;
          private readonly Language _language;


        public NumberOfPositionsClosedWithoutFilledService(IJobVacancyRepository jobVacancyRepository,
          IMapper mapper)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
        }


        public async Task<ServiceOutput> GetNumberOfPositionsClosed(GetFilterNumberOfPositionsClosedRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterNumberOfPositionsClosedResponse>();

                var MyJob = await _jobVacancyRepository.FindPagedAsync(x => (filter.ClosingDateFrom == null || (x.ClosingDate.Value.Date >= filter.ClosingDateFrom.Value.Date)) &&
                    (filter.ClosingDateTo == null || (x.ClosingDate.Value.Date <= filter.ClosingDateTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.JobTitleCode)) &&
                    (filter.SectorList == null || !filter.SectorList.Any() || filter.SectorList.Select(x => x.Id).Contains(x.SectorCode)) &&
                   (filter.IsOpen == null || (!(bool)filter.IsOpen && x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed)) &&
                    (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed)&&
                    (filter.StartDatePostingFrom == null || (x.StartDatePosting.Value.Date >= filter.StartDatePostingFrom.Value.Date)) &&
                    (filter.StartDatePostingTo == null || (x.StartDatePosting.Value.Date <= filter.StartDatePostingTo.Value.Date))&&
                    (string.IsNullOrEmpty(filter.Search) || x.JobTitleEN.Contains(filter.Search)
                     || x.JobTitleAR.Contains(filter.Search)
                     || x.Code.Contains(filter.Search)
                     || x.SectorAR.Contains(filter.Search)
                     || x.SectorEN.Contains(filter.Search)

                     || x.LocationAR.Contains(filter.Search)
                     || x.LocationEN.Contains(filter.Search)
                     
                     || x.DepartmentAR.Contains(filter.Search)
                     || x.DepartmentEN.Contains(filter.Search)
                     || x.GeneralDepartmentAR.Contains(filter.Search)
                     || x.GeneralDepartmentEN.Contains(filter.Search)),
                include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus),                
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                MyJobdata = _mapper.Map<List<JobVacancy>, List<GetFilterNumberOfPositionsClosedResponse>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });


            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportAllNumberOfPositionsClosed(ExcelNumberOfPositionsClosedRequest filter)
        {
            try
            {
                var MyJobdata = new List<List<ExcelNumberOfPositionsClosedResponse>>();

                var MyJob = await _jobVacancyRepository.FindAllAsync(x => (filter.ClosingDateFrom == null || (x.ClosingDate.Value.Date >= filter.ClosingDateFrom.Value.Date)) &&
                   (filter.ClosingDateTo == null || (x.ClosingDate.Value.Date <= filter.ClosingDateTo.Value.Date)) &&//change created date to close date
                   (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.JobTitleCode)) &&
                   (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.LocationCode))&&
                   (x.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed),
                 include:
                 src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus),
                  orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobapplication = _mapper.Map<List<JobVacancy>, List<ExcelNumberOfPositionsClosedResponse>>(MyJob.ToList());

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

        public async Task<ServiceOutput> CustomExportAllNumberOfPositionsClosed(CustomNumberOfPositionsClosedRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = OverviewDashboardCustomData.GetNumberOfPositionsClosedExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();

                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();

                var data = await _jobVacancyRepository.CustomNumberOfPositionsClosedExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    OverviewDashboardCustomData.GetNumberOfPositionsClosedExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    OverviewDashboardCustomData.GetNumberOfPositionsClosedExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "NumberOfPositionsClosed", header.ToArray(), colNamesLst.ToArray());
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
