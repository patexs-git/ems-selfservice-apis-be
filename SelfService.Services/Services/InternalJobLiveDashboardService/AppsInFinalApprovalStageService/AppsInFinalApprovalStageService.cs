using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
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
    public class AppsInFinalApprovalStageService :
        ServiceResponse,
        IAppsInFinalApprovalStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;
        public AppsInFinalApprovalStageService(IJobApplicationRepository jobApplicationRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }
        public async Task<ServiceOutput> GetFilterAppsInFinalApprovalStageList(GetFilterAppsInFinalApprovalStageRequest model)
        {
            try
            {
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInFinalApprovalStage dataRecruiter = await GetFilterAppsInFinalApprovalStageListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        AppsInFinalApprovalStage dataHRBP = await GetFilterAppsInFinalApprovalStageListForHRBP(model);
                        return GetPaginatedResponse(dataHRBP.Data, dataHRBP.Count, Convert.ToInt32(Math.Ceiling((double)dataHRBP.Count / model.Take)));
                        break;
                }
                return GetResponse(null, "ERR_INT_54", false);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> ExportAllAppsInFinalApprovalStageList(ExcelReportAppsInFinalApprovalStageRequest model)
        {
            try
            {
                List<ExcelReportAppsInFinalApprovalStageResponse> AppsInFinalApprovalStageRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInFinalApprovalStageRequest = await ExportAllAppsInFinalApprovalStageListForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        AppsInFinalApprovalStageRequest = await ExportAllAppsInFinalApprovalStageListForHRBP(model);
                        break;
                }

                if (!AppsInFinalApprovalStageRequest.Any())
                    return GetResponse(null, "SUCCESS_14");

                return GetResponse(AppsInFinalApprovalStageRequest);
            }

            catch (Exception)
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
        public async Task<ServiceOutput> CustomExportApproversNameAppsInFinalApprovalStage(CustomExportApproversNameAppsInFinalApprovalStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetApproversNameAppsInFinalApprovalStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobApplicationRepository.CustomApproversNameAppsInFinalApprovalStageExportForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobApplicationRepository.CustomApproversNameAppsInFinalApprovalStageExportForHRBP(model);
                        break;
                }
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetApproversNameAppsInFinalApprovalStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetApproversNameAppsInFinalApprovalStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();
                if (data == null || data.Count == 0)
                {
                    return GetResponse(null, "ERR_EMS_50", false);
                }
                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "ApproversNameAppsInFinalApprovalStage", header.ToArray(), colNamesLst.ToArray());
              
                    return GetResponse(requestsExcelSheet);
               
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }

        #region predicate

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInFinalApprovalStageRequest(GetFilterAppsInFinalApprovalStageRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(item =>
            item.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance ||
            item.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR ||
            item.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Governor);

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
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.Code));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationCode));

            //if (filter.approvalStartDateFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.approvalStartDateFrom.Value.Date);

            //if (filter.approvalStartDateTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.approvalStartDateTo.Value.Date);

            if (filter.SectorDeputyShip.Any())
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.JobVacancy.SectorCode));

            if (filter.SLAStatus != "0")
                predicate = predicate.And(item => filter.SLAStatus.Contains(item.SlaStatusId.ToString()));

            //if (filter.ApproverName.Any()) ?? need to discuss
            //    predicate = predicate.And(item => filter.ApproverName.Contains(item.ApproverNameEn)
            //    || filter.ApproverName.Contains(item.ApproverNameAr));

            //search actions
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item =>
                item.JobVacancy.JobTitleEN.Contains(filter.Search)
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
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(x => 
            (x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR ||
            x.JobVacancy.RequestPendingOn.PendingOnCode == PendingOn.Governor) &&
            (x.JobVacancy.SectorCode != null && emp.SectorCode != null && x.JobVacancy.SectorCode == emp.SectorCode) && // end sector condition 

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

            //if (filter.approvalStartDateFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.approvalStartDateFrom.Value.Date);

            //if (filter.approvalStartDateTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.approvalStartDateTo.Value.Date);

            return predicate;
        }

        #endregion

        #region private method
        private async Task<AppsInFinalApprovalStage> GetFilterAppsInFinalApprovalStageListForRecruiter(GetFilterAppsInFinalApprovalStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInFinalApprovalStageRequest(model),
                       include: src => src.Include(j => j.JobVacancy).ThenInclude(j => j.RequestPendingOn).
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

                                                    Position =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                       : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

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
            return new AppsInFinalApprovalStage { Count = totalCount, Data = AppsInFinalApprovalStageList };
        }
        private async Task<AppsInFinalApprovalStage> GetFilterAppsInFinalApprovalStageListForHRBP(GetFilterAppsInFinalApprovalStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInFinalApprovalStageRequest(model),
                       include: src => src.Include(j => j.JobVacancy).ThenInclude(j => j.RequestPendingOn).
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

                                                    Position =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                       : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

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
            return new AppsInFinalApprovalStage { Count = totalCount, Data = AppsInFinalApprovalStageList };
        }
        private async Task<List<ExcelReportAppsInFinalApprovalStageResponse>> ExportAllAppsInFinalApprovalStageListForRecruiter(ExcelReportAppsInFinalApprovalStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInFinalApprovalStageRequestExcelReport(model),
           include: src => src.Include(j => j.JobVacancy).ThenInclude(j => j.RequestPendingOn)
           //orderBy: src => src.OrderByDescending(el => el.CreatedDate)
           );
            var AppsInFinalApprovalStageRequest = (from item in data
                                                   select new ExcelReportAppsInFinalApprovalStageResponse
                                                   {
                                                       Position =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                       : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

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
            return AppsInFinalApprovalStageRequest;
        }
        private async Task<List<ExcelReportAppsInFinalApprovalStageResponse>> ExportAllAppsInFinalApprovalStageListForHRBP(ExcelReportAppsInFinalApprovalStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInFinalApprovalStageRequestExcelReport(model),
           include: src => src.Include(j => j.JobVacancy).ThenInclude(j => j.RequestPendingOn)
           //orderBy: src => src.OrderByDescending(el => el.CreatedDate)
           );
            var AppsInFinalApprovalStageRequest = (from item in data
                                                   select new ExcelReportAppsInFinalApprovalStageResponse
                                                   {
                                                       Position =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                       : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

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
            return AppsInFinalApprovalStageRequest;
        }

        #endregion

    }
}
