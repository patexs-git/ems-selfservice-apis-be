using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using System.Globalization;
using ServiceStack;
using MoreLinq;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Domain.Enum;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService
{
    public class AppsInRecruiterScreeningStageService :
        ServiceResponse,
        IAppsInRecruiterScreeningStageService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public AppsInRecruiterScreeningStageService(
            IJobVacancyRepository jobVacancyRepository
           , IEmployeeProfileRepository empProfileRepository
            )
        {
            _jobVacancyRepository = jobVacancyRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }
        public async Task<ServiceOutput> GetFilterAppsInRecruiterScreeningStageList(GetFilterAppsInRecruiterScreeningStgRequest model)
        {
            #region to be discuss
            //var x = _jobVacancyRepository.FindAllQuery().Include(r => r.Request).ThenInclude(t => t.Tasks)
            //    .Select(el => el.Request).ToList();

            //var reqId = new List<Guid?>();
            //foreach (var request in x)
            //{
            //    //var task = request.Tasks.OrderByDescending(t => t.CreatedDate).FirstOrDefault(); 
            //    //if (task.AdditionalDataEditableLevel == "4") 
            //    //    reqId.Add(task.RequestId);
            //    var task = request.Tasks
            //        .OrderByDescending(t => t.CreatedDate)
            //        .Where(a =>
            //         a.AdditionalDataEditableLevel == "4"
            //         && a.AdditionalDataEditableLevel != null)
            //        .Select(t => (Guid?)t.RequestId)
            //        .FirstOrDefault();

            //    //.Take(1);
            //    //.RequestId; 
            //    //if(task.AdditionalDataEditableLevel != null)
            //    //if (task?.AdditionalDataEditableLevel == "4" && task.AdditionalDataEditableLevel != null) 
            //    //reqId.Add(task.RequestId);
            //    //var data = x.Where(c => reqId.Contains(c.Id));
            //    //if (!reqId.Any())
            //    //    return GetResponse(null);
            //    //else
            //    //return GetResponse(data.ToList());

            //}
            ////if (!reqId.Any()) return null;
            ////var data = x.Where(c => reqId.Contains(c.Id)); 
            ////return GetResponse(data);
            //return GetResponse(reqId.ToList().Count());
            #endregion

            try
            {
                switch (model.RoleCode)
                {
                   
                    case PendingOnVacancyLiveDashboard.HRBP:
                        AppsInRecruiterScreeningStage dataHRBP = await GetFilterAppsInRecruiterScreeningStageListForHRBP(model);
                        return GetPaginatedResponse(dataHRBP.Data, dataHRBP.Count, Convert.ToInt32(Math.Ceiling((double)dataHRBP.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInRecruiterScreeningStage dataRecruiter = await GetFilterAppsInRecruiterScreeningStageListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                    
                }
                return GetResponse(null, "ERR_INT_54", false);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> ExportAllAppsInRecruiterScreeningStageList(ExcelReportAppsInRecruiterScreeningStgRequest model)
        {
            try
            {
                var AppsInRecruiterScreeningStgList = new List<List<ExcelReportAppsInRecruiterScreeningStgResponse>>();
                List<ExcelReportAppsInRecruiterScreeningStgResponse> AppsInRecruiterScreeningStgRequest = null;
                switch (model.RoleCode)
                {
                    
                    case PendingOnVacancyLiveDashboard.HRBP:
                        AppsInRecruiterScreeningStgRequest = await ExportAllAppsInRecruiterScreeningStageListForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInRecruiterScreeningStgRequest = await ExportAllAppsInRecruiterScreeningStageListForRecruiter(model);
                        break;
                   
                }

                AppsInRecruiterScreeningStgList.Add(AppsInRecruiterScreeningStgRequest);
                if (AppsInRecruiterScreeningStgList[0].Count() > 0)
                {
                    var AppsInRecruiterScreeningStgExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInRecruiterScreeningStgList, _language);
                    var sheet = AppsInRecruiterScreeningStgExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(AppsInRecruiterScreeningStgList);
                }
                return GetResponse(null, "SUCCESS_14");
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> CustomExportAppsInRecruiterScreeningStage(CustomExportAppsInRecruiterScreeningStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInRecruiterScreeningStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobVacancyRepository.CustomAppsInRecruiterScreeningStageExportForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobVacancyRepository.CustomAppsInRecruiterScreeningStageExportForRecruiter(model);
                        break;
                }
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();
                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetAppsInRecruiterScreeningStageCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetAppsInRecruiterScreeningStageCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();
                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "AppsInRecruiterScreeningStage", header.ToArray(), colNamesLst.ToArray());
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

        #region predicate
        private Expression<Func<JobVacancy, bool>> PredicateAppsInRecruiterScreeningStgExcelReport(ExcelReportAppsInRecruiterScreeningStgRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item =>
            ////item.ToBeRecruited ??
            item.ToBeRecruited == true);
            predicate = predicate.And(item => item.RequestPendingOn.PendingOnCode == filter.RoleCode);
            predicate = predicate.And(x => (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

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
              );

            if (filter == null)
                return predicate;

            // JobTitleId not founed in job app added or not as job vacancy ???
            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobTitleEN)
                || filter.Position.Contains(item.JobTitleAR));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.LocationEN)
                || filter.Location.Contains(item.LocationAR));

            if (filter.ScreeningStartDateFrom.HasValue)
                predicate = predicate.And(item => item.EndDatePosting.Value.Date >= filter.ScreeningStartDateFrom.Value.Date);

            if (filter.ScreeningStartDateTo.HasValue)
                predicate = predicate.And(item => item.EndDatePosting.Value.Date <= filter.ScreeningStartDateTo.Value.Date);
            return predicate;
        }
        private Expression<Func<JobVacancy, bool>> PredicateAppsInRecruiterScreeningStgRequest(GetFilterAppsInRecruiterScreeningStgRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.ToBeRecruited == true);
            //predicate = predicate.And(item =>
            //item.Request.Tasks
            //.Select(el => el.Request.Tasks
            //.Where(t => t.Request.Tasks.OrderByDescending(t => t.CreatedDate)
            //.FirstOrDefault());
            //.OrderByDescending(t => t.CreatedDate).FirstOrDefault()
            //.FirstOrDefault));
            //item.ToBeRecruited ??
            //item.ToBeRecruited == true);
            predicate = predicate.And(item => item.RequestPendingOn.PendingOnCode == filter.RoleCode);
            predicate = predicate.And(x => (x.SectorCode != null && emp.SectorCode != null && x.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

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
              );

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobTitleCode));

            if (filter.SectorDeputyShip.Any())
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.SectorCode));

            if (filter.ScreeningStartDateFrom.HasValue)
                predicate = predicate.And(item => item.EndDatePosting.Value.Date >= filter.ScreeningStartDateFrom.Value.Date);

            if (filter.ScreeningStartDateTo.HasValue)
                predicate = predicate.And(item => item.EndDatePosting.Value.Date <= filter.ScreeningStartDateTo.Value.Date);

            //search actions
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item =>
                   item.JobTitleEN.Contains(filter.Search)
                || item.JobTitleAR.Contains(filter.Search)
                || item.Code.Contains(filter.Search)
                || item.SectorEN.Contains(filter.Search)
                || item.SectorAR.Contains(filter.Search)
                || item.GeneralDepartmentEN.Contains(filter.Search)
                || item.GeneralDepartmentAR.Contains(filter.Search)
                || item.DepartmentEN.Contains(filter.Search)
                || item.DepartmentAR.Contains(filter.Search)
                || item.LocationAR.Contains(filter.Search)
                || item.LocationEN.Contains(filter.Search)
                //|| item.RecruiterEN.Contains(filter.Search)
                //|| item.RecruiterAr.Contains(filter.Search)  ???
                || item.Recruiter.Contains(filter.Search)
                || item.SlaStatusEN.Contains(filter.Search)
                || item.SlaStatusAR.Contains(filter.Search)
                );

            return predicate;
        }
        #endregion

        #region private method
        private async Task<AppsInRecruiterScreeningStage> GetFilterAppsInRecruiterScreeningStageListForHRBP(GetFilterAppsInRecruiterScreeningStgRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateAppsInRecruiterScreeningStgRequest(model),
                 orderBy: src => src.OrderByDescending(el => el.EndDatePosting),
                 skip: (int)model.Skip,
                 take: (int)model.Take);

            var appsInRecruiterScreeningStgResponseList = (from item in data
                                                           select new GetFilterAppsInRecruiterScreeningStgResponse
                                                           {
                                                               Id = item.Id,
                                                               Code = item.Code,

                                                               Position =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.Code + " - " + item.JobTitleEN
                                                                      : item.Code + " - " + item.JobTitleAR,

                                                               SectorDeputyShip =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.SectorEN
                                                                      : item.SectorAR,

                                                               GeneralDepartment =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.GeneralDepartmentEN
                                                                      : item.GeneralDepartmentAR,

                                                               Department =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.DepartmentEN
                                                                      : item.DepartmentAR,

                                                               Location =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.LocationEN
                                                                      : item.LocationAR,

                                                               // need to add recruiter Ne, AR ??
                                                               RecruiterName =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.Recruiter // item.RecruiterEn
                                                                      : item.Recruiter,// item.RecruiterAr,

                                                               ScreeningStartDate =
                                                                      item.EndDatePosting.HasValue ?
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                                      item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                                      : null,

                                                               SLAStatus =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.SlaStatusEN
                                                                      : item.SlaStatusAR,

                                                           }).ToList();

            return new AppsInRecruiterScreeningStage { Count = totalCount, Data = appsInRecruiterScreeningStgResponseList };
        }
        private async Task<AppsInRecruiterScreeningStage> GetFilterAppsInRecruiterScreeningStageListForRecruiter(GetFilterAppsInRecruiterScreeningStgRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateAppsInRecruiterScreeningStgRequest(model),
                  orderBy: src => src.OrderByDescending(el => el.EndDatePosting),
                  skip: (int)model.Skip,
                  take: (int)model.Take);

            var appsInRecruiterScreeningStgResponseList = (from item in data
                                                           select new GetFilterAppsInRecruiterScreeningStgResponse
                                                           {
                                                               Id = item.Id,
                                                               Code = item.Code,

                                                               Position =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.Code + " - " + item.JobTitleEN
                                                                      : item.Code + " - " + item.JobTitleAR,

                                                               SectorDeputyShip =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.SectorEN
                                                                      : item.SectorAR,

                                                               GeneralDepartment =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.GeneralDepartmentEN
                                                                      : item.GeneralDepartmentAR,

                                                               Department =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.DepartmentEN
                                                                      : item.DepartmentAR,

                                                               Location =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.LocationEN
                                                                      : item.LocationAR,

                                                               // need to add recruiter Ne, AR ??
                                                               RecruiterName =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.Recruiter // item.RecruiterEn
                                                                      : item.Recruiter,// item.RecruiterAr,

                                                               ScreeningStartDate =
                                                                      item.EndDatePosting.HasValue ?
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                                      item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                                      : null,

                                                               SLAStatus =
                                                                      Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                      ? item.SlaStatusEN
                                                                      : item.SlaStatusAR,

                                                           }).ToList();

            return new AppsInRecruiterScreeningStage { Count = totalCount, Data = appsInRecruiterScreeningStgResponseList };
        }
        private async Task<List<ExcelReportAppsInRecruiterScreeningStgResponse>> ExportAllAppsInRecruiterScreeningStageListForHRBP(ExcelReportAppsInRecruiterScreeningStgRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateAppsInRecruiterScreeningStgExcelReport(model),
             orderBy: src => src.OrderByDescending(el => el.EndDatePosting));
            var AppsInRecruiterScreeningStgRequest = (from item in data
                                                      select new ExcelReportAppsInRecruiterScreeningStgResponse
                                                      {
                                                          Position =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.Code + " - " + item.JobTitleEN
                                                          : item.Code + " - " + item.JobTitleAR,

                                                          SectorDeputyShip =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SectorEN
                                                          : item.SectorAR,

                                                          GeneralDepartment =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.GeneralDepartmentEN
                                                          : item.GeneralDepartmentAR,

                                                          Department =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.DepartmentEN
                                                          : item.DepartmentAR,

                                                          Location =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.LocationEN
                                                          : item.LocationAR,

                                                          // need to add recruiter EN, AR ??
                                                          RecruiterName =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.Recruiter // item.RecruiterEn
                                                          : item.Recruiter,// item.RecruiterAr,

                                                          ScreeningStartDate =
                                                          item.EndDatePosting.HasValue ?
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                          item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                          : null,

                                                          SLAStatus =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SlaStatusEN
                                                          : item.SlaStatusAR,

                                                      }).ToList();

            return AppsInRecruiterScreeningStgRequest;
        }
        private async Task<List<ExcelReportAppsInRecruiterScreeningStgResponse>> ExportAllAppsInRecruiterScreeningStageListForRecruiter(ExcelReportAppsInRecruiterScreeningStgRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateAppsInRecruiterScreeningStgExcelReport(model),
                        orderBy: src => src.OrderByDescending(el => el.EndDatePosting));
            var AppsInRecruiterScreeningStgRequest = (from item in data
                                                      select new ExcelReportAppsInRecruiterScreeningStgResponse
                                                      {
                                                          Position =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.Code + " - " + item.JobTitleEN
                                                          : item.Code + " - " + item.JobTitleAR,

                                                          SectorDeputyShip =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SectorEN
                                                          : item.SectorAR,

                                                          GeneralDepartment =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.GeneralDepartmentEN
                                                          : item.GeneralDepartmentAR,

                                                          Department =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.DepartmentEN
                                                          : item.DepartmentAR,

                                                          Location =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.LocationEN
                                                          : item.LocationAR,

                                                          // need to add recruiter EN, AR ??
                                                          RecruiterName =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.Recruiter // item.RecruiterEn
                                                          : item.Recruiter,// item.RecruiterAr,

                                                          ScreeningStartDate =
                                                          item.EndDatePosting.HasValue ?
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                          item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                          : null,

                                                          SLAStatus =
                                                          Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SlaStatusEN
                                                          : item.SlaStatusAR,

                                                      }).ToList();

            return AppsInRecruiterScreeningStgRequest;
        }
        #endregion

    }
}
