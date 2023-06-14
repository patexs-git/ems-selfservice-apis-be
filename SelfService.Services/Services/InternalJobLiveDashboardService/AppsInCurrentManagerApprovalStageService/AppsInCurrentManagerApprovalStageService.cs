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

        public AppsInCurrentManagerApprovalStageService(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
        }
        public async Task<ServiceOutput> ExportAllAppsInCurrentManagerApprovalStageList(ExcelReportAppsInCurrentManagerRequest model)
        {
            try
            {
                var AppsInCurrentManagerList = new List<List<ExcelReportAppsInCurrentManagerResponse>>();

                var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInCurrentManagerApprovalStageExcelReport(model),
                include: src => src.Include(j => j.JobVacancy),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                var AppsInCurrentManagerRequest = (from item in data
                                              select new ExcelReportAppsInCurrentManagerResponse
                                              {
                                                  Position = item.JobVacancy.JobTitleId != null ?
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

                                                    Position = item.JobVacancy.JobTitleId != null ?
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

                return GetPaginatedResponse(AppsInCurrentManagerList, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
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

        #region predicate

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInCurrentManagerApprovalStageRequest(GetFilterAppsInCurrentManagerRequest filter)
        {
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(item =>
            item.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER); 

            if (filter == null)
                return predicate;

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.JobTitleId.Value));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationId.Value));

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
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
            predicate = predicate.And(item =>
            item.RequestPendingOn.PendingOnCode == PendingOn.DIRECTMANAGER);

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

        public async Task<ServiceOutput> CustomExportAppsInCurrentManagerApprovalStageList(CustomExportAppsInCurrentManagerApprovalStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInCurrentManagerApprovalStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                var data = await _jobApplicationRepository.CustomAppsInCurrentManagerApprovalStageExport(model);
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


    }
}
