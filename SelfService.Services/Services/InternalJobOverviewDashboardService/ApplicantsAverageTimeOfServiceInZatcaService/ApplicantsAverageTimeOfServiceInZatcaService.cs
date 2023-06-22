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
 using SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService.Dto;
using Youxel.BaseServices;
using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard;
using SelfService.Domain.DTO.OverviewDashboardDto;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService
{
    public class ApplicantsAverageTimeOfServiceInZatcaService : ServiceResponse, IApplicantsAverageTimeOfServiceInZatcaService
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;


        public ApplicantsAverageTimeOfServiceInZatcaService(IJobApplicationRepository jobApplicationRepository, IMapper mapper)
        {

            _jobApplicationRepository = jobApplicationRepository;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
        }


        public async Task<ServiceOutput> GetAllApplicantsAverageTimeOfServiceInZatca(GetFilterApplicantsAvgTimeOfServiceInZatcaRequest filter)
        {
            try
            {
                var MyJobdata = new List<GetFilterApplicantsAvgTimeOfServiceInZatcaResponse>();

                var MyJob = await _jobApplicationRepository.FindPagedAsync(x => (filter.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= filter.ApplicationDateFrom.Value.Date)) &&
                    (filter.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= filter.ApplicationDateTo.Value.Date)) &&
                    (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Select(x => x.Id).Contains(x.JobVacancy.JobTitleCode)) &&
                    (filter.SectorList == null || !filter.SectorList.Any() || filter.SectorList.Select(x => x.Id).Contains(x.JobVacancy.SectorCode)) &&
                    (filter.Status == null || filter.Status == "0" || filter.Status == "9" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.Closed) || filter.Status == "2" && (x.JobVacancy.RequestStatusId == (int)SelfService.Domain.Enum.Status.InProgress)) &&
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
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)filter.Skip, take: (int)filter.Take);

                MyJobdata = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<GetFilterApplicantsAvgTimeOfServiceInZatcaResponse>>(MyJob.Item2.ToList());

                if (MyJobdata == null)
                    return GetResponse(null, null, false);

                return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });


            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }

        public async Task<ServiceOutput> ExportAllApplicantsAverageTimeOfServiceInZatca(ExcelApplicantsAvgTimeOfServiceInZatcaRequest filter)
        {
            try
            {
                var MyJobdata = new List<List<ExcelApplicantsAvgTimeOfServiceInZatcaResponse>>();

                var MyJob = await _jobApplicationRepository.FindAllAsync(x => (filter.ApplicationDateFrom == null || (x.CreatedDate.Value.Date >= filter.ApplicationDateFrom.Value.Date)) &&
                   (filter.ApplicationDateTo == null || (x.CreatedDate.Value.Date <= filter.ApplicationDateTo.Value.Date)) &&
                   (filter.PositionList == null || !filter.PositionList.Any() || filter.PositionList.Contains(x.JobVacancy.JobTitleCode)) &&
                   (filter.LocationList == null || !filter.LocationList.Any() || filter.LocationList.Contains(x.LocationId)),
                   include:
                src => src.Include(ta => ta.Request)
                .Include(ta => ta.RequestStatus)
                .Include(ta => ta.JobVacancy).ThenInclude(v => v.RequestStatus)
                .Include(ta => ta.EmployeeProfile),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var jobApplication = _mapper.Map<List<SelfService.Entities.Entities.JobApplication>, List<ExcelApplicantsAvgTimeOfServiceInZatcaResponse>>(MyJob.ToList());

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

        public async Task<ServiceOutput> CustomExportAllApplicantsAverageTimeOfServiceInZatca(CustomExcelAppAvgTimeOfServiceInZatcaRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = OverviewDashboardCustomData.GetAppAvgTimeOfServiceInZatcaCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                var data = await _jobApplicationRepository.CustomAppAvgInZatcaExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    OverviewDashboardCustomData.GetAppAvgTimeOfServiceInZatcaCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    OverviewDashboardCustomData.GetAppAvgTimeOfServiceInZatcaCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "ApplicantsAverageTimeOfServiceInZatca", header.ToArray(), colNamesLst.ToArray());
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
