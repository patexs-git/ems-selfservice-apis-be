using LinqKit;
using Microsoft.EntityFrameworkCore;
using MoreLinq;
using RestSharp.Extensions;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using PendingOn = SelfService.Domain.Enum.PendingOn;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService
{
    public class AppsInCurrentManagerApprovalStageService :
        ServiceResponse,
        IAppsInCurrentManagerApprovalStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public AppsInCurrentManagerApprovalStageService(IJobApplicationRepository jobApplicationRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }
        public async Task<ServiceOutput> ExportAllAppsInCurrentManagerApprovalStageList(ExcelReportAppsInCurrentManagerRequest model)
        {
            try
            {
                var AppsInCurrentManagerList = new List<List<ExcelReportAppsInCurrentManagerResponse>>();

                List<ExcelReportAppsInCurrentManagerResponse> AppsInCurrentManagerRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HRBP:
                        AppsInCurrentManagerRequest = await GetAllManagersNameAppsInCurrentManagerApprovalStageListForHRBP(model);
                        break;
                }
                AppsInCurrentManagerList.Add(AppsInCurrentManagerRequest);
                if (AppsInCurrentManagerList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInCurrentManagerList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(AppsInCurrentManagerList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> GetFilterAppsInCurrentManagerApprovalStageList(GetFilterAppsInCurrentManagerRequest model)
        {
            try
            {
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HRBP:
                        AppsInCurrentManager dataHRBP = await GetFilterAppsInCurrentManagerListForHRBP(model);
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
        public async Task<ServiceOutput> GetAllManagersNameAppsInCurrentManagerApprovalStageList()
        {
            try
            {
                var data = await _jobApplicationRepository.FindAllAsync(el => el.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER);

                var ManagerNmAppsInCurrentManagerList = (from item in data
                                                         select new ManagersNameListResponse
                                                         {
                                                             ManagerNameEn = item.ManagerNameEn,
                                                             ManagerNameAr = item.ManagerNameAr,
                                                             ManagerEmail = item.ManagerEmail,
                                                         }).ToList().DistinctBy(el => el.ManagerNameAr).DistinctBy(el => el.ManagerNameEn);
               
                ManagerNmAppsInCurrentManagerList = ManagerNmAppsInCurrentManagerList == null ? new List<ManagersNameListResponse>() : ManagerNmAppsInCurrentManagerList;

                return GetResponse(ManagerNmAppsInCurrentManagerList);
            }
            catch (Exception ex)
            {
                return GetResponse(new List<ManagersNameListResponse>());
            }

        }
        public async Task<ServiceOutput> GetAllEmployeesNameAppsInCurrentManagerApprovalStageList()
        {
            try
            {
                var data = await _jobApplicationRepository.FindAllAsync(el => el.RequestPendingOn.PendingOnCode == PendingOn.MANAGER);

                var EmpNmAppsInCurrentManagerList = (from item in data
                                                     select new EmployeesNameListResponse
                                                     {
                                                         EmployeeNameEn = item.EmployeeNameEn,
                                                         EmployeeNameAr = item.EmployeeNameAr,
                                                         EmployeeNameId = item.EmployeeCode,
                                                     }).ToList().DistinctBy(el => el.EmployeeNameAr).DistinctBy(el => el.EmployeeNameEn);

                EmpNmAppsInCurrentManagerList = EmpNmAppsInCurrentManagerList == null ? new List<EmployeesNameListResponse>() : EmpNmAppsInCurrentManagerList;

                return GetResponse(EmpNmAppsInCurrentManagerList);
            }
            catch (Exception ex)
            {
                return GetResponse(new List<EmployeesNameListResponse>());
            }

        }
        public async Task<ServiceOutput> CustomExportAppsInCurrentManagerApprovalStageList(CustomExportAppsInCurrentManagerApprovalStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInCurrentManagerApprovalStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobApplicationRepository.CustomAppsInCurrentManagerApprovalStageExportForHRBP(model);
                        break;
                }
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetAppsInCurrentManagerApprovalStageCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetAppsInCurrentManagerApprovalStageCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "AppsInCurrentManagerApprovalStage", header.ToArray(), colNamesLst.ToArray());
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

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInCurrentManagerApprovalStageRequest(GetFilterAppsInCurrentManagerRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(item =>
            item.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER);
           // predicate = predicate.And(item => item.RequestPendingOn.PendingOnCode == filter.RoleCode);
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

            if (filter.DateOfApplicationFrom.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date >= filter.DateOfApplicationFrom.Value.Date);

            if (filter.DateOfApplicationTo.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date <= filter.DateOfApplicationTo.Value.Date);

            if (filter.Sector.Any())
                predicate = predicate.And(item => filter.Sector.Contains(Convert.ToInt32(item.SectorId)));

            if (filter.ManagerName.Any())
                predicate = predicate.And(item => filter.ManagerName.Contains(item.ManagerNameEn)
                || filter.ManagerName.Contains(item.ManagerNameAr));

            if (filter.EmployeeName.Any())
                predicate = predicate.And(item => filter.EmployeeName.Contains(item.EmployeeNameEn) 
                || filter.EmployeeName.Contains(item.EmployeeNameAr));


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
                || item.JobVacancy.LocationAR.Contains(filter.Search)
                || item.JobVacancy.LocationEN.Contains(filter.Search)
                || item.EmployeeCode.Contains(filter.Search)
                || item.EmployeeNameEn.Contains(filter.Search)
                || item.EmployeeNameAr.Contains(filter.Search)
                || item.SectorEn.Contains(filter.Search)
                || item.SectorAr.Contains(filter.Search)
                || item.ManagerNameEn.Contains(filter.Search)
                || item.ManagerNameAr.Contains(filter.Search)
                || item.SectorEn.Contains(filter.Search)
                || item.SectorAr.Contains(filter.Search)
                || item.GeneralDepartmentEn.Contains(filter.Search)
                || item.GeneralDepartmentAr.Contains(filter.Search)
                || item.LocationEn.Contains(filter.Search)
                || item.LocationAr.Contains(filter.Search)
                || item.SlaStatusEn.Contains(filter.Search)
                || item.SlaStatusAr.Contains(filter.Search)
                );

            return predicate;
        }

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInCurrentManagerApprovalStageExcelReport(ExcelReportAppsInCurrentManagerRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(item =>
            item.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER);
          //  predicate = predicate.And(item => item.RequestPendingOn.PendingOnCode == filter.RoleCode);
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

            if (filter.DateOfApplicationFrom.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date >= filter.DateOfApplicationFrom.Value.Date);

            if (filter.DateOfApplicationTo.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date <= filter.DateOfApplicationTo.Value.Date);

            return predicate;
        }

        #endregion

        #region private method
        private async Task<AppsInCurrentManager> GetFilterAppsInCurrentManagerListForHRBP(GetFilterAppsInCurrentManagerRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInCurrentManagerApprovalStageRequest(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate),
               skip: (int)model.Skip,
               take: (int)model.Take);

            var AppsInCurrentManagerList = (from item in data
                                            select new GetFilterAppsInCurrentManagerResponse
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
                                                ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                Location =
                                                Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                Employee = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                ? item.EmployeeCode + " - " + item.EmployeeNameEn
                                                : item.EmployeeCode + " - " + item.EmployeeNameAr,

                                                ManagerName =
                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.ManagerNameEn
                                              : item.ManagerNameAr,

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

                                                DateOfApplication =
                                                  item.CreatedDate.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                  item.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                                SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                ? item.SlaStatusEn : item.SlaStatusAr,
                                            }).ToList();
            return new AppsInCurrentManager { Count = totalCount, Data = AppsInCurrentManagerList };
        }
        private async Task<List<ExcelReportAppsInCurrentManagerResponse>> GetAllManagersNameAppsInCurrentManagerApprovalStageListForHRBP(ExcelReportAppsInCurrentManagerRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInCurrentManagerApprovalStageExcelReport(model),
                              include: src => src.Include(j => j.JobVacancy),
                              orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            var AppsInCurrentManagerRequest = (from item in data
                                               select new ExcelReportAppsInCurrentManagerResponse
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

                                                   ManagerName =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.ManagerNameEn
                                                   : item.ManagerNameAr,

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

                                                   DateOfApplication =
                                                       item.CreatedDate.HasValue ?
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                       ? item.CreatedDate.Value.ToString("dd MMM yyyy") :
                                                       item.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                       : null,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                     ? item.SlaStatusEn : item.SlaStatusAr,
                                               }).ToList();
            return AppsInCurrentManagerRequest;
        }

        #endregion


    }
}
