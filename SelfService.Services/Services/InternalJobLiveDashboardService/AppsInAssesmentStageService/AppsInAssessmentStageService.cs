using LinqKit;
using Microsoft.EntityFrameworkCore;
using RestSharp.Extensions;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssesmentStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService.Dto;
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

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInAssessmentStageService
{
    public class AppsInAssessmentStageService:
        ServiceResponse,
        IAppsInAssessmentStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;
        public AppsInAssessmentStageService(IJobApplicationRepository jobApplicationRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }


        public async Task<ServiceOutput> GetFilterAppsInAssessmentStageList(GetFilterAppsInAssessmentStageRequest model)
        {
            try
            {
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        AppsInAssesmentStage dataHiringManager = await GetFilterAppsInAssessmentStageForHiringManager(model);
                        return GetPaginatedResponse(dataHiringManager.Data, dataHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        AppsInAssesmentStage dataGMOfHiringManager = await GetFilterAppsInAssessmentStageForGMOfHiringManager(model);
                        return GetPaginatedResponse(dataGMOfHiringManager.Data, dataGMOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataGMOfHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        AppsInAssesmentStage dataDeputyGovernorOfHiringManager = await GetFilterAppsInAssessmentStageForDeputyGovernorOfHiringManager(model);
                        return GetPaginatedResponse(dataDeputyGovernorOfHiringManager.Data, dataDeputyGovernorOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataDeputyGovernorOfHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.ZatcaAcademy:
                        AppsInAssesmentStage dataZatcaAcademy = await GetFilterAppsInAssessmentStageForZatcaAcademy(model);
                        return GetPaginatedResponse(dataZatcaAcademy.Data, dataZatcaAcademy.Count, Convert.ToInt32(Math.Ceiling((double)dataZatcaAcademy.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance:
                        AppsInAssesmentStage dataEMSGMTalentManagementAndPerformance = await GetFilterAppsInAssessmentStageForEMSGMTalentManagementAndPerformance(model);
                        return GetPaginatedResponse(dataEMSGMTalentManagementAndPerformance.Data, dataEMSGMTalentManagementAndPerformance.Count, Convert.ToInt32(Math.Ceiling((double)dataEMSGMTalentManagementAndPerformance.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR:
                        AppsInAssesmentStage dataEMSDeputyGovernorHR = await GetFilterAppsInAssessmentStageForEMSDeputyGovernorHR(model);
                        return GetPaginatedResponse(dataEMSDeputyGovernorHR.Data, dataEMSDeputyGovernorHR.Count, Convert.ToInt32(Math.Ceiling((double)dataEMSDeputyGovernorHR.Count / model.Take)));
                        break;
                }
                return GetResponse(null, "ERR_INT_54", false);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> ExportAllAppsInAssessmentStageList(ExcelReportAppsInAssessmentStageRequest model)
        {
            try
            {
                var AppsInAssessmentStageList = new List<List<ExcelReportAppsInAssessmentStageResponse>>();

                List<ExcelReportAppsInAssessmentStageResponse> AppsInAssessmentStageRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        AppsInAssessmentStageRequest = await ExcelReportAppsInAssessmentStageForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        AppsInAssessmentStageRequest = await ExcelReportAppsInAssessmentStageForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        AppsInAssessmentStageRequest = await ExcelReportAppsInAssessmentStageForDeputyGovernorOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.ZatcaAcademy:
                        AppsInAssessmentStageRequest = await ExcelReportAppsInAssessmentStageForZatcaAcademy(model);
                        break;
                    case PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance:
                        AppsInAssessmentStageRequest = await ExcelReportAppsInAssessmentStageForEMSGMTalentManagementAndPerformance(model);
                        break;
                    case PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR:
                        AppsInAssessmentStageRequest = await ExcelReportAppsInAssessmentStageForEMSDeputyGovernorHR(model);
                        break;
                }
                AppsInAssessmentStageList.Add(AppsInAssessmentStageRequest);
                if (AppsInAssessmentStageList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInAssessmentStageList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(AppsInAssessmentStageList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> CustomExportAppsInAssessmentStage(CustomExportAppsInAssessmentStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInAssessmentStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        data = await _jobApplicationRepository.CustomAppsInAssessmentStageExportForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        data = await _jobApplicationRepository.CustomAppsInAssessmentStageExportForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        data = await _jobApplicationRepository.CustomAppsInAssessmentStageExportForDeputyGovernorOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.ZatcaAcademy:
                        data = await _jobApplicationRepository.CustomAppsInAssessmentStageExportForZatcaAcademy(model);
                        break;
                    case PendingOnVacancyLiveDashboard.EMSGMTalentManagementAndPerformance:
                        data = await _jobApplicationRepository.CustomAppsInAssessmentStageExportForEMSGMTalentManagementAndPerformance(model);
                        break;
                    case PendingOnVacancyLiveDashboard.EMSDeputyGovernorHR:
                        data = await _jobApplicationRepository.CustomAppsInAssessmentStageExportForEMSDeputyGovernorHR(model);
                        break;
                }
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetAppsInAssessmentStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetAppsInAssessmentStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "AppsInAssessmentStage", header.ToArray(), colNamesLst.ToArray());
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
        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInAssessmentStageRequest(GetFilterAppsInAssessmentStageRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            //predicate = predicate.And(item =>
            //item.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER); ?? condition 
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

            if (filter.Sector.Any())
                predicate = predicate.And(item => filter.Sector.Contains(item.JobVacancy.SectorCode));

            //if (filter.RecruiterName.Any()) ??
            //    predicate = predicate.And(item => filter.RecruiterName.Contains(item.RecruiterNameEn)
            //    || filter.RecruiterName.Contains(item.RecruiterNameAr));

            if (filter.SLAStatus != "0")
                predicate = predicate.And(item => filter.SLAStatus.Contains(item.SlaStatusId.ToString()));

            //if (filter.AssessmentStatus.ToString() != "0") 
            ////predicate = predicate.And(item => filter.AssessmentStatus.Contains(Convert.ToString(item.IsAssessmentDone)));
            //predicate = predicate.And(item => filter.AssessmentStatus == item.IsAssessmentDone);

            //search action
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item =>
                item.JobVacancy.Title.Contains(filter.Search)||
                 item.JobVacancy.JobTitleEN.Contains(filter.Search)
                || item.JobVacancy.JobTitleAR.Contains(filter.Search)
                || item.JobVacancy.Code.Contains(filter.Search)
                || item.JobVacancy.SectorEN.Contains(filter.Search)
                || item.JobVacancy.SectorAR.Contains(filter.Search)
                || item.JobVacancy.LocationAR.Contains(filter.Search)
                || item.JobVacancy.LocationEN.Contains(filter.Search)
                || item.EmployeeNameEn.Contains(filter.Search)
                || item.EmployeeNameAr.Contains(filter.Search)
                || item.EmployeeCode.Contains(filter.Search)
                || item.SectorEn.Contains(filter.Search)
                || item.SectorAr.Contains(filter.Search)
                || item.LocationEn.Contains(filter.Search)
                || item.LocationAr.Contains(filter.Search)
                || item.SlaStatusEn.Contains(filter.Search)
                || item.SlaStatusAr.Contains(filter.Search)
                || item.JobVacancy.Recruiter.Contains(filter.Search)
                //||item.IsAssessmentDone.Value.ToString().Contains(filter.Search)
                //|| item.RecruiterEn.Contains(filter.Search) ??
                //|| item.RecruiterAr.Contains(filter.Search)
                //|| item.AssessmentStatusEn.Contains(filter.Search)
                //|| item.AssessmentStatusAr.Contains(filter.Search)
                );

            return predicate;
        }
        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInAssessmentStageRequestExcelReport(ExcelReportAppsInAssessmentStageRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            //predicate = predicate.And(item =>
            //item.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER); ?? condition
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

            //if (filter.DateOfInitaitingProcessFrom.HasValue)
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.DateOfInitaitingProcessFrom.Value.Date);

            //if (filter.DateOfInitaitingProcessTo.HasValue)
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date <= filter.DateOfInitaitingProcessTo.Value.Date);

            return predicate;
        }
        #endregion

        #region private method
        private async Task<AppsInAssesmentStage> GetFilterAppsInAssessmentStageForHiringManager(GetFilterAppsInAssessmentStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInAssessmentStageRequest(model),
                   include: src => src.Include(j => j.JobVacancy).
                   Include(j => j.Request).ThenInclude(t => t.Tasks),
                   //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                   skip: (int)model.Skip,
                   take: (int)model.Take);

            var AppsInAssessmentStageList = (from item in data
                                             select new GetFilterAppsInAssessmentStageResponse
                                             {
                                                 Id = item.Id,
                                                 VacancyId = item.JobVacancy.Id,
                                                 Code = item.JobVacancy.Code,
                                                 Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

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

                                                 //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                 //? item.AssessmentStatusEn
                                                 //: item.AssessmentStatusAr,

                                                 // nader
                                                 AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "اكتمل" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير مكتمل" : null,

                                                 SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                             }).ToList();

            return new AppsInAssesmentStage { Count = totalCount, Data = AppsInAssessmentStageList };
        }
        private async Task<AppsInAssesmentStage> GetFilterAppsInAssessmentStageForGMOfHiringManager(GetFilterAppsInAssessmentStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInAssessmentStageRequest(model),
                   include: src => src.Include(j => j.JobVacancy).
                   Include(j => j.Request).ThenInclude(t => t.Tasks),
                   //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                   skip: (int)model.Skip,
                   take: (int)model.Take);

            var AppsInAssessmentStageList = (from item in data
                                             select new GetFilterAppsInAssessmentStageResponse
                                             {
                                                 Id = item.Id,
                                                 VacancyId = item.JobVacancy.Id,
                                                 Code = item.JobVacancy.Code,
                                                 Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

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

                                                 //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                 //? item.AssessmentStatusEn
                                                 //: item.AssessmentStatusAr,

                                                 // nader
                                                 AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "اكتمل" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير مكتمل" : null,

                                                 SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                             }).ToList();

            return new AppsInAssesmentStage { Count = totalCount, Data = AppsInAssessmentStageList };
        }
        private async Task<AppsInAssesmentStage> GetFilterAppsInAssessmentStageForDeputyGovernorOfHiringManager(GetFilterAppsInAssessmentStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInAssessmentStageRequest(model),
                   include: src => src.Include(j => j.JobVacancy).
                   Include(j => j.Request).ThenInclude(t => t.Tasks),
                   //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                   skip: (int)model.Skip,
                   take: (int)model.Take);

            var AppsInAssessmentStageList = (from item in data
                                             select new GetFilterAppsInAssessmentStageResponse
                                             {
                                                 Id = item.Id,
                                                 VacancyId = item.JobVacancy.Id,
                                                 Code = item.JobVacancy.Code,
                                                 Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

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

                                                 //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                 //? item.AssessmentStatusEn
                                                 //: item.AssessmentStatusAr,

                                                 // nader
                                                 AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "اكتمل" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير مكتمل" : null,

                                                 SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                             }).ToList();

            return new AppsInAssesmentStage { Count = totalCount, Data = AppsInAssessmentStageList };
        }
        private async Task<AppsInAssesmentStage> GetFilterAppsInAssessmentStageForZatcaAcademy(GetFilterAppsInAssessmentStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInAssessmentStageRequest(model),
                   include: src => src.Include(j => j.JobVacancy).
                   Include(j => j.Request).ThenInclude(t => t.Tasks),
                   //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                   skip: (int)model.Skip,
                   take: (int)model.Take);

            var AppsInAssessmentStageList = (from item in data
                                             select new GetFilterAppsInAssessmentStageResponse
                                             {
                                                 Id = item.Id,
                                                 VacancyId = item.JobVacancy.Id,
                                                 Code = item.JobVacancy.Code,
                                                 Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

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

                                                 //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                 //? item.AssessmentStatusEn
                                                 //: item.AssessmentStatusAr,

                                                 // nader
                                                 AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "اكتمل" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير مكتمل" : null,

                                                 SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                             }).ToList();

            return new AppsInAssesmentStage { Count = totalCount, Data = AppsInAssessmentStageList };
        }
        private async Task<AppsInAssesmentStage> GetFilterAppsInAssessmentStageForEMSGMTalentManagementAndPerformance(GetFilterAppsInAssessmentStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInAssessmentStageRequest(model),
                   include: src => src.Include(j => j.JobVacancy).
                   Include(j => j.Request).ThenInclude(t => t.Tasks),
                   //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                   skip: (int)model.Skip,
                   take: (int)model.Take);

            var AppsInAssessmentStageList = (from item in data
                                             select new GetFilterAppsInAssessmentStageResponse
                                             {
                                                 Id = item.Id,
                                                 VacancyId = item.JobVacancy.Id,
                                                 Code = item.JobVacancy.Code,
                                                 Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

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

                                                 //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                 //? item.AssessmentStatusEn
                                                 //: item.AssessmentStatusAr,

                                                 // nader
                                                 AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "اكتمل" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير مكتمل" : null,

                                                 SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                             }).ToList();

            return new AppsInAssesmentStage { Count = totalCount, Data = AppsInAssessmentStageList };
        }
        private async Task<AppsInAssesmentStage> GetFilterAppsInAssessmentStageForEMSDeputyGovernorHR(GetFilterAppsInAssessmentStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInAssessmentStageRequest(model),
                   include: src => src.Include(j => j.JobVacancy).
                   Include(j => j.Request).ThenInclude(t => t.Tasks),
                   //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                   skip: (int)model.Skip,
                   take: (int)model.Take);

            var AppsInAssessmentStageList = (from item in data
                                             select new GetFilterAppsInAssessmentStageResponse
                                             {
                                                 Id = item.Id,
                                                 VacancyId = item.JobVacancy.Id,
                                                 Code = item.JobVacancy.Code,
                                                 Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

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

                                                 //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                 //? item.AssessmentStatusEn
                                                 //: item.AssessmentStatusAr,

                                                 // nader
                                                 AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "اكتمل" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير مكتمل" : null,

                                                 SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                             }).ToList();

            return new AppsInAssesmentStage { Count = totalCount, Data = AppsInAssessmentStageList };
        }
        private async Task<List<ExcelReportAppsInAssessmentStageResponse>> ExcelReportAppsInAssessmentStageForHiringManager(ExcelReportAppsInAssessmentStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInAssessmentStageRequestExcelReport(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInAssessmentStageRequest = (from item in data
                                                select new ExcelReportAppsInAssessmentStageResponse
                                                {
                                                    Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

                                                    SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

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

                                                    //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    //? item.AssessmentStatusEn
                                                    //: item.AssessmentStatusAr,

                                                    // nader 
                                                    AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "محدد" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير محدد" : null,

                                                    SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                                }).ToList();
            return AppsInAssessmentStageRequest;
        }
        private async Task<List<ExcelReportAppsInAssessmentStageResponse>> ExcelReportAppsInAssessmentStageForGMOfHiringManager(ExcelReportAppsInAssessmentStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInAssessmentStageRequestExcelReport(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInAssessmentStageRequest = (from item in data
                                                select new ExcelReportAppsInAssessmentStageResponse
                                                {
                                                    Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

                                                    SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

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

                                                    //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    //? item.AssessmentStatusEn
                                                    //: item.AssessmentStatusAr,

                                                    // nader 
                                                    AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "محدد" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير محدد" : null,

                                                    SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                                }).ToList();
            return AppsInAssessmentStageRequest;
        }
        private async Task<List<ExcelReportAppsInAssessmentStageResponse>> ExcelReportAppsInAssessmentStageForDeputyGovernorOfHiringManager(ExcelReportAppsInAssessmentStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInAssessmentStageRequestExcelReport(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInAssessmentStageRequest = (from item in data
                                                select new ExcelReportAppsInAssessmentStageResponse
                                                {
                                                    Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

                                                    SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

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

                                                    //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    //? item.AssessmentStatusEn
                                                    //: item.AssessmentStatusAr,

                                                    // nader 
                                                    AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "محدد" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير محدد" : null,

                                                    SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                                }).ToList();
            return AppsInAssessmentStageRequest;
        }
        private async Task<List<ExcelReportAppsInAssessmentStageResponse>> ExcelReportAppsInAssessmentStageForZatcaAcademy(ExcelReportAppsInAssessmentStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInAssessmentStageRequestExcelReport(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInAssessmentStageRequest = (from item in data
                                                select new ExcelReportAppsInAssessmentStageResponse
                                                {
                                                    Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

                                                    SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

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

                                                    //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    //? item.AssessmentStatusEn
                                                    //: item.AssessmentStatusAr,

                                                    // nader 
                                                    AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "محدد" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير محدد" : null,

                                                    SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                                }).ToList();
            return AppsInAssessmentStageRequest;
        }
        private async Task<List<ExcelReportAppsInAssessmentStageResponse>> ExcelReportAppsInAssessmentStageForEMSGMTalentManagementAndPerformance(ExcelReportAppsInAssessmentStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInAssessmentStageRequestExcelReport(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInAssessmentStageRequest = (from item in data
                                                select new ExcelReportAppsInAssessmentStageResponse
                                                {
                                                    Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

                                                    SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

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

                                                    //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    //? item.AssessmentStatusEn
                                                    //: item.AssessmentStatusAr,

                                                    // nader 
                                                    AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "محدد" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير محدد" : null,

                                                    SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                                }).ToList();
            return AppsInAssessmentStageRequest;
        }
        private async Task<List<ExcelReportAppsInAssessmentStageResponse>> ExcelReportAppsInAssessmentStageForEMSDeputyGovernorHR(ExcelReportAppsInAssessmentStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInAssessmentStageRequestExcelReport(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInAssessmentStageRequest = (from item in data
                                                select new ExcelReportAppsInAssessmentStageResponse
                                                {
                                                    Position = item.JobVacancy.JobTitleCode != null ?
                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                    : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR
                                                    : null,

                                                    SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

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

                                                    //AssessmentStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    //? item.AssessmentStatusEn
                                                    //: item.AssessmentStatusAr,

                                                    // nader 
                                                    AssessmentStatus =
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Done" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                 ? "Not Done" :
                                                 (item.IsAssessmentDone == true &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "محدد" :
                                                 (item.IsAssessmentDone == false &&
                                                 Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                 ? "غير محدد" : null,

                                                    SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.SlaStatusEn
                                                   : item.SlaStatusAr,
                                                }).ToList();
            return AppsInAssessmentStageRequest;
        }
        #endregion

    }
}
