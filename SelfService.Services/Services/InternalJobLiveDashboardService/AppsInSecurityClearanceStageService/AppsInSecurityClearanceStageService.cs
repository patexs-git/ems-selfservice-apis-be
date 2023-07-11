using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService
{
    public class AppsInSecurityClearanceStageService:
        ServiceResponse,
        IAppsInSecurityClearanceStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;
        public AppsInSecurityClearanceStageService(IJobApplicationRepository jobApplicationRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }

        public async Task<ServiceOutput> ExportAllAppsInSecurityClearanceStageList(ExcelReportAppsInSecurityClearanceStageRequest model)
        {
            try
            {
                var AppsInSecurityClearanceStageList = new List<List<ExcelReportAppsInSecurityClearanceStageResponse>>();
                List<ExcelReportAppsInSecurityClearanceStageResponse> AppsInSecurityClearanceStageRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInSecurityClearanceStageRequest = await ExportAllAppsInSecurityClearanceStageListForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.SecurityUnit:
                        AppsInSecurityClearanceStageRequest = await ExportAllAppsInSecurityClearanceStageListForSecurity(model);
                        break;
                }

                AppsInSecurityClearanceStageList.Add(AppsInSecurityClearanceStageRequest);
                if (AppsInSecurityClearanceStageList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInSecurityClearanceStageList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(AppsInSecurityClearanceStageList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetFilterAppsInSecurityClearanceStageList(GetFilterAppsInSecurityClearanceStageRequest model)
        {
            try
            {

                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInSecurityClearanceStage dataRecruiter = await GetFilterAppsInSecurityClearanceStageListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.SecurityUnit:
                        AppsInSecurityClearanceStage dataSecurityUnit = await GetFilterAppsInSecurityClearanceStageListForSecurity(model);
                        return GetPaginatedResponse(dataSecurityUnit.Data, dataSecurityUnit.Count, Convert.ToInt32(Math.Ceiling((double)dataSecurityUnit.Count / model.Take)));
                        break;
                    
                }
                return GetResponse(null, "ERR_INT_54", false);
            
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> CustomExportAppsInSecurityClearanceStage(CustomExportAppsInSecurityClearanceStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInSecurityClearanceStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data =  await _jobApplicationRepository.CustomAppsInSecurityClearanceStageExportForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.SecurityUnit:
                        data = await _jobApplicationRepository.CustomAppsInSecurityClearanceStageExportForSecurity(model);
                        break;
                }
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetAppsInSecurityClearanceStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetAppsInSecurityClearanceStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "AppsInSecurityClearanceStage", header.ToArray(), colNamesLst.ToArray());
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

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInSecurityClearanceStageRequest(GetFilterAppsInSecurityClearanceStageRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            //predicate = predicate.And(item =>
            //item.RequestPendingOn.PendingOnCode == PendingOn.); ?? condition 
            predicate = predicate.And(item => item.RequestPendingOn.PendingOnCode == filter.RoleCode);
            predicate = predicate.And(x => (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels
              );

            if (filter == null)
                return predicate;

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.JobTitleCode));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationCode));

            //if (filter.DateOfInitaitingProcessFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.DateOfInitaitingProcessFrom.Value.Date);

            //if (filter.DateOfInitaitingProcessTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.DateOfInitaitingProcessTo.Value.Date);

            if (filter.SectorDeputyShip.Any())
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.JobVacancy.SectorCode));

            if (filter.SLAStatus != "0")
                predicate = predicate.And(item => filter.SLAStatus.Contains(item.SlaStatusId.ToString()));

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
                || item.JobVacancy.Recruiter.Contains(filter.Search)
                //|| item.RecruiterEn.Contains(filter.Search) ??
                //|| item.RecruiterAr.Contains(filter.Search)
                );

            return predicate;
        }

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInSecurityClearanceStageRequestExcelReport(ExcelReportAppsInSecurityClearanceStageRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            //predicate = predicate.And(item =>
            //item.RequestPendingOn.PendingOnCode == PendingOn.); ?? condition
            predicate = predicate.And(item => item.RequestPendingOn.PendingOnCode == filter.RoleCode);
            predicate = predicate.And(x => (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 

               ((x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode != null && x.JobVacancy.GeneralDepartmentCode == emp.GeneralDepartmentCode) ||
               (x.JobVacancy.GeneralDepartmentCode == null && emp.GeneralDepartmentCode == null) ||
               (x.JobVacancy.GeneralDepartmentCode != null && emp.GeneralDepartmentCode == null)) &&  //end general department conditions

               ((x.JobVacancy.DepartmentCode != null && emp.DepartmentCode != null && x.JobVacancy.DepartmentCode == emp.DepartmentCode) ||
               (x.JobVacancy.DepartmentCode == null && emp.DepartmentCode == null) ||
               (x.JobVacancy.DepartmentCode != null && emp.DepartmentCode == null)) &&  //end department condition

               ((x.JobVacancy.DevisionCode != null && emp.DevisionCode != null && x.JobVacancy.DevisionCode == emp.DevisionCode) ||
               (x.JobVacancy.DevisionCode == null && emp.DevisionCode == null) ||
               (x.JobVacancy.DevisionCode != null && emp.DevisionCode == null)) && // end devision condition

               ((x.JobVacancy.SectionCode != null && emp.SectionCode != null && x.JobVacancy.SectionCode == emp.SectionCode) ||
               (x.JobVacancy.SectionCode == null && emp.SectionCode == null) ||
               (x.JobVacancy.SectionCode != null && emp.SectionCode == null)) && // end section condition

              ((x.JobVacancy.UnitCode != null && emp.UnitCode != null && x.JobVacancy.UnitCode == emp.UnitCode) ||
              (x.JobVacancy.UnitCode == null && emp.UnitCode == null) ||
              (x.JobVacancy.UnitCode != null && emp.UnitCode == null)) // end unit condition and 6 levels
              );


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

            //if (filter.DateOfInitaitingProcessFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.DateOfInitaitingProcessFrom.Value.Date);

            //if (filter.DateOfInitaitingProcessTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.DateOfInitaitingProcessTo.Value.Date);

            return predicate;
        }

        #endregion


        #region private method
        private async Task<AppsInSecurityClearanceStage> GetFilterAppsInSecurityClearanceStageListForRecruiter(GetFilterAppsInSecurityClearanceStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInSecurityClearanceStageRequest(model),
                    include: src => src.Include(j => j.JobVacancy).
                    Include(j => j.Request).ThenInclude(t => t.Tasks),
                    //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                    skip: (int)model.Skip,
                    take: (int)model.Take);

            var AppsInSecurityClearanceStageList = (from item in data
                                                    select new GetFilterAppsInSecurityClearanceStageResponse
                                                    {
                                                        Id = item.Id,
                                                        VacancyId = item.JobVacancy.Id,
                                                        Code = item.JobVacancy.Code,
                                                        Position = item.JobVacancy.JobTitleCode != null ?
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

                                                        //RecruiterName =
                                                        //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                        //? item.RecruiterNameEn
                                                        //: item.RecruiterNameAr,

                                                        // need to add recruiter Ne, AR ??
                                                        RecruiterName =
                                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                  ? item.JobVacancy.Recruiter // item.RecruiterEn
                                                                  : item.JobVacancy.Recruiter,// item.RecruiterAr,

                                                        //DateOfInitaitingProcess =
                                                        //  item.CreatedDate.HasValue ?
                                                        //  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                        //  ? item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                        //  item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                        //  : null,

                                                        SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SlaStatusEn
                                                          : item.SlaStatusAr,
                                                    }).ToList();
            return new AppsInSecurityClearanceStage { Count = totalCount, Data = AppsInSecurityClearanceStageList };
        }
        private async Task<AppsInSecurityClearanceStage> GetFilterAppsInSecurityClearanceStageListForSecurity(GetFilterAppsInSecurityClearanceStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInSecurityClearanceStageRequest(model),
                    include: src => src.Include(j => j.JobVacancy).
                    Include(j => j.Request).ThenInclude(t => t.Tasks),
                    //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                    skip: (int)model.Skip,
                    take: (int)model.Take);

            var AppsInSecurityClearanceStageList = (from item in data
                                                    select new GetFilterAppsInSecurityClearanceStageResponse
                                                    {
                                                        Id = item.Id,
                                                        VacancyId = item.JobVacancy.Id,
                                                        Code = item.JobVacancy.Code,
                                                        Position = item.JobVacancy.JobTitleCode != null ?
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

                                                        //RecruiterName =
                                                        //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                        //? item.RecruiterNameEn
                                                        //: item.RecruiterNameAr,

                                                        // need to add recruiter Ne, AR ??
                                                        RecruiterName =
                                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                  ? item.JobVacancy.Recruiter // item.RecruiterEn
                                                                  : item.JobVacancy.Recruiter,// item.RecruiterAr,

                                                        //DateOfInitaitingProcess =
                                                        //  item.CreatedDate.HasValue ?
                                                        //  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                        //  ? item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                        //  item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                        //  : null,

                                                        SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SlaStatusEn
                                                          : item.SlaStatusAr,
                                                    }).ToList();
            return new AppsInSecurityClearanceStage { Count = totalCount, Data = AppsInSecurityClearanceStageList };
        }
        private async Task<List<ExcelReportAppsInSecurityClearanceStageResponse>> ExportAllAppsInSecurityClearanceStageListForRecruiter(ExcelReportAppsInSecurityClearanceStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInSecurityClearanceStageRequestExcelReport(model),
            include: src => src.Include(j => j.JobVacancy),
            orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var AppsInSecurityClearanceStageRequest = (from item in data
                                                       select new ExcelReportAppsInSecurityClearanceStageResponse
                                                       {
                                                           Position = item.JobVacancy.JobTitleCode != null ?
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

                                                           //RecruiterName =
                                                           //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                           //? item.RecruiterNameEn
                                                           //: item.RecruiterNameAr,

                                                           // need to add recruiter Ne, AR ??
                                                           RecruiterName =
                                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                  ? item.JobVacancy.Recruiter // item.RecruiterEn
                                                                  : item.JobVacancy.Recruiter,// item.RecruiterAr,

                                                           //DateOfInitaitingProcess =
                                                           //  item.CreatedDate.HasValue ?
                                                           //  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                           //  ? item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                           //  item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                           //  : null,

                                                           SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SlaStatusEn
                                                          : item.SlaStatusAr,
                                                       }).ToList();
            return AppsInSecurityClearanceStageRequest;
        }
        private async Task<List<ExcelReportAppsInSecurityClearanceStageResponse>> ExportAllAppsInSecurityClearanceStageListForSecurity(ExcelReportAppsInSecurityClearanceStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInSecurityClearanceStageRequestExcelReport(model),
            include: src => src.Include(j => j.JobVacancy),
            orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var AppsInSecurityClearanceStageRequest = (from item in data
                                                       select new ExcelReportAppsInSecurityClearanceStageResponse
                                                       {
                                                           Position = item.JobVacancy.JobTitleCode != null ?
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

                                                           //RecruiterName =
                                                           //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                           //? item.RecruiterNameEn
                                                           //: item.RecruiterNameAr,

                                                           // need to add recruiter Ne, AR ??
                                                           RecruiterName =
                                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                  ? item.JobVacancy.Recruiter // item.RecruiterEn
                                                                  : item.JobVacancy.Recruiter,// item.RecruiterAr,

                                                           //DateOfInitaitingProcess =
                                                           //  item.CreatedDate.HasValue ?
                                                           //  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                           //  ? item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                           //  item.Request.Tasks.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                           //  : null,

                                                           SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                          ? item.SlaStatusEn
                                                          : item.SlaStatusAr,
                                                       }).ToList();
            return AppsInSecurityClearanceStageRequest;
        }

        #endregion


    }
}
