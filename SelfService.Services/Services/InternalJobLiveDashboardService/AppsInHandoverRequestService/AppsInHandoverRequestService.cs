using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.AppsInHandoverRequestDto;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using static SelfService.Services.Services.JobApplication.JobApplicationService;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInHandoverRequestService
{
  public  class AppsInHandoverRequestService: ServiceResponse, IAppsInHandoverRequestService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        public AppsInHandoverRequestService(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
        }

        public async Task<ServiceOutput> GetFilterAppsInHandoverRequestList(AppsInHandoverRequest model)
        {
            try
            {
                var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInHandoverRequest(model),
                    include: src => src.Include(j => j.JobVacancy).
                    Include(j => j.Request).ThenInclude(t => t.Tasks),
                    skip: (int)model.Skip,
                    take: (int)model.Take);

                var AppsInHandoverList = (from item in data
                                                        select new AppsInHandoverResponse
                                                        {
                                                            Id = item.Id,
                                                            VacancyId = item.JobVacancy.Id,
                                                            Code = item.JobVacancy.Code,
                                                            EmployeeWithCod = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.EmployeeCode + "-" + item.EmployeeNameEn
                                                              : item.EmployeeCode + "-" + item.EmployeeNameAr,

                                                            CurrentPosition = item.JobVacancy.JobTitleCode != null ?
                                                               Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                               ? item.JobCode + " - " + item.JobTitleEn
                                                               : item.JobCode + " - " + item.JobTitleAr
                                                               : null,

                                                            CurrentSectorDeputyShip =
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEn
                                                            : item.SectorAr,

                                                            CurrentGeneralDepartment =
                                                               Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEn
                                                            : item.GeneralDepartmentAr,

                                                            CurrentLocation =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEn
                                                              : item.LocationAr,

                                                            FuturePosition = item.JobVacancy.JobTitleCode != null ?
                                                               Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                               ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                               : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                               : null,

                                                            FutureSectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.JobVacancy.SectorEN
                                                              : item.JobVacancy.SectorAR,

                                                            FutureGeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.JobVacancy.GeneralDepartmentEN
                                                              : item.JobVacancy.GeneralDepartmentAR,

                                                            FutureLocation =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,
                                                            CurrentWith =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.CurrentTaskAssigneeNameEn : item.CurrentTaskAssigneeNameAr,

                                                            HandoverDate =
                                                                 item.HandoverDate.HasValue ?
                                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                 ? item.HandoverDate.Value.ToString("dd MMM yyyy") :
                                                                 item.HandoverDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                                 : null,

                                                        }).ToList();

                return GetPaginatedResponse(AppsInHandoverList, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> ExportAllAppsInHandoverRequestList(ExcelReportAppsInHandoverRequest model)
        {
            try
            {
                var appsInHandoverList = new List<List<ExcelReportAppsInHandoverResponse>>();

                var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInHandoverRequestExcelReport(model),
                include: src => src.Include(j => j.JobVacancy),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var appsInHandoverRequest = (from item in data
                                                           select new ExcelReportAppsInHandoverResponse
                                                           {
                                                               EmployeeWithCod = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.EmployeeCode + "-" + item.EmployeeNameEn
                                                              : item.EmployeeCode + "-" + item.EmployeeNameAr,

                                                               CurrentPosition = item.JobVacancy.JobTitleCode != null ?
                                                               Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                               ? item.JobCode + " - " + item.JobTitleEn
                                                               : item.JobCode + " - " + item.JobTitleAr
                                                               : null,

                                                               CurrentSectorDeputyShip =
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEn
                                                            : item.SectorAr,

                                                               CurrentGeneralDepartment =
                                                               Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEn
                                                            : item.GeneralDepartmentAr,

                                                               CurrentLocation =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEn
                                                              : item.LocationAr,

                                                               FuturePosition = item.JobVacancy.JobTitleCode != null ?
                                                               Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                               ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                               : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                               : null,

                                                               FutureSectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.JobVacancy.SectorEN
                                                              : item.JobVacancy.SectorAR,

                                                               FutureGeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.JobVacancy.GeneralDepartmentEN
                                                              : item.JobVacancy.GeneralDepartmentAR,

                                                               FutureLocation =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,
                                                               CurrentWith =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.CurrentTaskAssigneeNameEn : item.CurrentTaskAssigneeNameAr,
                                                               HandoverDate =
                                                                 item.HandoverDate.HasValue ?
                                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                 ? item.HandoverDate.Value.ToString("dd MMM yyyy") :
                                                                 item.HandoverDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                                 : null,


                                                           }).ToList();


                appsInHandoverList.Add(appsInHandoverRequest);
                if (appsInHandoverList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(appsInHandoverList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> CustomExportAllAppsInHandoverRequestList(CustomExcelReportAppsInHandoverRequest model)
        {
            try
            {
                if(model.NumColom.Count==0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetHandoverCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                // model.dataCustomeLst = LiveDashboardCustomData.GetHandoverCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value.QueryName).ToList();
                var data = await _jobApplicationRepository.CustomHandoveExpor(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();
                //LiveDashboardCustomData.GetHandoverCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetHandoverCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetHandoverCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "HandoverCustom", header.ToArray(), colNamesLst.ToArray());
                if (requestsExcelSheet != null)
                {
                    return GetResponse(requestsExcelSheet);
                }

                return GetResponse(null, "ERR_EMS_50",false);
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_51",false);
            }
        }


        #region predicate

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInHandoverRequest(AppsInHandoverRequest filter)
        {
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
          
            predicate = predicate.And(item => item.IsApplicationAccepted == true);

            if (filter == null)
                return predicate;
            if (filter.Position !=null && filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.JobTitleCode));


            if (filter.SectorDeputyShip.Any())
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.JobVacancy.SectorCode));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationCode));

            if (filter.DateOfHandoverFrom.HasValue) 
                predicate = predicate.And(item => item.HandoverDate.Value.Date >= filter.DateOfHandoverFrom.Value.Date);
            if (filter.ApproverName.Any())
                predicate = predicate.And(item => filter.ApproverName.Contains(item.CurrentTaskAssigneeUserId));

            if (filter.DateOfHandoverTo.HasValue) 
                predicate = predicate.And(item => item.HandoverDate.Value.Date <= filter.DateOfHandoverTo.Value.Date);
          
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item => item.JobVacancy.Title.Contains(filter.Search)
                || item.JobVacancy.JobTitleEN.Contains(filter.Search)
                || item.JobVacancy.JobTitleAR.Contains(filter.Search)
                || item.JobVacancy.Code.Contains(filter.Search)
                || item.JobVacancy.SectorEN.Contains(filter.Search)
                || item.JobVacancy.SectorAR.Contains(filter.Search)
                || item.JobVacancy.GeneralDepartmentEN.Contains(filter.Search)
                || item.JobVacancy.GeneralDepartmentAR.Contains(filter.Search)
                || item.JobVacancy.LocationAR.Contains(filter.Search)
                || item.JobVacancy.LocationEN.Contains(filter.Search)
                || item.EmployeeNameEn.Contains(filter.Search)
                || item.EmployeeNameAr.Contains(filter.Search)
                || item.SectorEn.Contains(filter.Search)
                || item.SectorAr.Contains(filter.Search)
                || item.GeneralDepartmentEn.Contains(filter.Search)
                || item.GeneralDepartmentAr.Contains(filter.Search)
                || item.LocationEn.Contains(filter.Search)
                || item.LocationAr.Contains(filter.Search)
                || item.JobTitleAr.Contains(filter.Search)
                || item.JobTitleEn.Contains(filter.Search)
                || item.EmployeeCode.Contains(filter.Search)
                || item.JobVacancy.Recruiter.Contains(filter.Search)
                );

            return predicate;
        }

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInHandoverRequestExcelReport(ExcelReportAppsInHandoverRequest filter)
        {
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(item => item.IsApplicationAccepted == true);

            if (filter == null)
                return predicate;

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.JobTitleEN)
                    || filter.Position.Contains(item.JobVacancy.JobTitleAR));

            if (!string.IsNullOrWhiteSpace(filter.Location))
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationEN)
                || filter.Location.Contains(item.JobVacancy.LocationAR));

            if (!string.IsNullOrWhiteSpace(filter.SectorDeputyShip))
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.JobVacancy.SectorEN)
                || filter.SectorDeputyShip.Contains(item.JobVacancy.SectorAR));

            return predicate;
        }

        #endregion          

    }
}
