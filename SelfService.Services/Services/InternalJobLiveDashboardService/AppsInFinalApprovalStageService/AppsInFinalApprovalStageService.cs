using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService
{
    public class AppsInFinalApprovalStageService:
        ServiceResponse,
        IAppsInFinalApprovalStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        public AppsInFinalApprovalStageService(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
        }

        public async Task<ServiceOutput> ExportAllAppsInFinalApprovalStageList(ExcelReportAppsInFinalApprovalStageRequest model)
        {
            try
            {
                var AppsInFinalApprovalStageList = new List<List<ExcelReportAppsInFinalApprovalStageResponse>>();

                var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInFinalApprovalStageRequestExcelReport(model),
                include: src => src.Include(j => j.JobVacancy)
                //orderBy: src => src.OrderByDescending(el => el.CreatedDate)
                );

                var AppsInFinalApprovalStageRequest = (from item in data
                                                      select new ExcelReportAppsInFinalApprovalStageResponse
                                                      {
                                                          Position = item.JobVacancy.JobTitleId != null ?
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                          : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                          : null,

                                                          SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                          GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.JobVacancy.GeneralDepartmentEN
                                                         : item.JobVacancy.GeneralDepartmentAR,

                                                          Location =
                                                         Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                          Employee = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.EmployeeCode + " - " + item.EmployeeNameEn
                                                         : item.EmployeeCode + " - " + item.EmployeeNameAr,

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

                                                          // need to be disuss
                                                          // ApproverName =
                                                          //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          //? item.
                                                          //: item.,

                                                          // need to be disuss
                                                          //ApprovalStartDate =
                                                          //  item.CreatedDate.HasValue ?
                                                          //  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          //  ? item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                          //  item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                          //  : null,

                                                          SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.SlaStatusEn
                                                         : item.SlaStatusAr,
                                                      }).ToList();


                AppsInFinalApprovalStageList.Add(AppsInFinalApprovalStageRequest);
                if (AppsInFinalApprovalStageList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInFinalApprovalStageList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(AppsInFinalApprovalStageList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetFilterAppsInFinalApprovalStageList(GetFilterAppsInFinalApprovalStageRequest model)
        {
            try
            {
                var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInFinalApprovalStageRequest(model),
                    include: src => src.Include(j => j.JobVacancy).
                    Include(j => j.Request).ThenInclude(t => t.Tasks),
                    //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                    skip: (int)model.Skip,
                    take: (int)model.Take);

                var AppsInFinalApprovalStageList = (from item in data
                                                   select new GetFilterAppsInFinalApprovalStageResponse
                                                   {
                                                       Id = item.Id,
                                                       VacancyId = item.JobVacancy.Id,
                                                       Code = item.JobVacancy.Code,

                                                       Position = item.JobVacancy.JobTitleId != null ?
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                          : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                          : null,

                                                       GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.JobVacancy.GeneralDepartmentEN
                                                         : item.JobVacancy.GeneralDepartmentAR,

                                                       SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.JobVacancy.SectorEN
                                                         : item.JobVacancy.SectorAR,

                                                       Location =
                                                         Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                       Employee = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.EmployeeCode + " - " + item.EmployeeNameEn
                                                         : item.EmployeeCode + " - " + item.EmployeeNameAr,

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

                                                       // need to be disuss
                                                       // ApproverName =
                                                       //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       //? item.
                                                       //: item.,

                                                       // need to be disuss
                                                       //ApprovalStartDate =
                                                       //  item.CreatedDate.HasValue ?
                                                       //  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       //  ? item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                       //  item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                       //  : null,

                                                       SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                         ? item.SlaStatusEn
                                                         : item.SlaStatusAr,
                                                   }).ToList();

                return GetPaginatedResponse(AppsInFinalApprovalStageList, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetAllApproversNameAppsInFinalApprovalStageList()
        {
            try
            {
                // need to be discuss
                var data = _jobApplicationRepository.GetAll();
                //.Where(el => el.RequestPendingOn.PendingOnCode == PendingOn.);

                var ApproverNmAppsInFinalApprovalList = (from item in data
                                                         select new ApproversNameListResponse
                                                         {
                                                             //ApproverNameEn = item.ApproverNameEn,
                                                             //ApproverNameAr = item.ApproverNameAr,
                                                             //ApproverEmail = item.ApproverEmail,
                                                         }).ToList();
                                                         //DistinctBy(el => el.ApproverNameAr).DistinctBy(el => el.ApproverNameEn);

                return GetResponse(ApproverNmAppsInFinalApprovalList);
            }
            catch (Exception ex)
            {
                return GetResponse(null);
            }

        }

        #region predicate

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInFinalApprovalStageRequest(GetFilterAppsInFinalApprovalStageRequest filter)
        {
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);

            if (filter == null)
                return predicate;

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.JobTitleId.Value));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationId.Value));

            //if (filter.approvalStartDateFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.approvalStartDateFrom.Value.Date);

            //if (filter.approvalStartDateTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.approvalStartDateTo.Value.Date);

            if (filter.SectorDeputyShip.Any())
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.JobVacancy.SectorId));

            if (filter.SLAStatus != "0")
                predicate = predicate.And(item => filter.SLAStatus.Contains(item.SlaStatusId.ToString()));

            //if (filter.ApproverName.Any()) ?? need to discuss
            //    predicate = predicate.And(item => filter.ApproverName.Contains(item.ApproverNameEn)
            //    || filter.ApproverName.Contains(item.ApproverNameAr));

            //search actions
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
                || item.EmployeeCode.Contains(filter.Search)
                || item.SectorEn.Contains(filter.Search)
                || item.SectorAr.Contains(filter.Search)
                || item.GeneralDepartmentEn.Contains(filter.Search)
                || item.GeneralDepartmentAr.Contains(filter.Search)
                || item.LocationEn.Contains(filter.Search)
                || item.LocationAr.Contains(filter.Search)
                || item.SlaStatusEn.Contains(filter.Search)
                || item.SlaStatusAr.Contains(filter.Search)
                //|| item.ApproverEn.Contains(filter.Search) ??
                //|| item.ApproverAr.Contains(filter.Search)
                );

            return predicate;
        }

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInFinalApprovalStageRequestExcelReport(ExcelReportAppsInFinalApprovalStageRequest filter)
        {
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);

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

            //if (filter.approvalStartDateFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.approvalStartDateFrom.Value.Date);

            //if (filter.approvalStartDateTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.approvalStartDateTo.Value.Date);

            return predicate;
        }

        #endregion

        public async Task<ServiceOutput> CustomExportApproversNameAppsInFinalApprovalStage(CustomExportApproversNameAppsInFinalApprovalStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetApproversNameAppsInFinalApprovalStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                var data = await _jobApplicationRepository.CustomApproversNameAppsInFinalApprovalStageExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetApproversNameAppsInFinalApprovalStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetApproversNameAppsInFinalApprovalStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "ApproversNameAppsInFinalApprovalStage", header.ToArray(), colNamesLst.ToArray());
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
