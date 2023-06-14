using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Helpers;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCompensationStageService
{
    public class AppsInCompensationStageService:
        ServiceResponse,
        IAppsInCompensationStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        public AppsInCompensationStageService(IJobApplicationRepository jobApplicationRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
        }

        public async Task<ServiceOutput> ExportAllAppsInCompensationStageList(ExcelReportAppsInCompensationStageRequest model)
        {
            try
            {
                var AppsInCompensationStageList = new List<List<ExcelReportAppsInCompensationStageResponse>>();

                var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInCompensationStageRequestExcelReport(model),
                include: src => src.Include(j => j.JobVacancy)
                //orderBy: src => src.OrderByDescending(el => el.CreatedDate)
                );

                var AppsInCompensationStageRequest = (from item in data
                                                           select new ExcelReportAppsInCompensationStageResponse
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


                AppsInCompensationStageList.Add(AppsInCompensationStageRequest);
                if (AppsInCompensationStageList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInCompensationStageList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(AppsInCompensationStageList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetFilterAppsInCompensationStageList(GetFilterAppsInCompensationStageRequest model)
        {
            try
            {
                var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInCompensationStageRequest(model),
                    include: src => src.Include(j => j.JobVacancy).
                    Include(j => j.Request).ThenInclude(t => t.Tasks),
                    //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                    skip: (int)model.Skip,
                    take: (int)model.Take);

                var AppsInCompensationStageList = (from item in data
                                                        select new GetFilterAppsInCompensationStageResponse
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

                return GetPaginatedResponse(AppsInCompensationStageList, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }


        #region predicate

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInCompensationStageRequest(GetFilterAppsInCompensationStageRequest filter)
        {
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);

            if (filter == null)
                return predicate;

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobVacancy.JobTitleId.Value));

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.JobVacancy.LocationId.Value));

            //if (filter.DateOfInitaitingProcessFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.DateOfInitaitingProcessFrom.Value.Date);

            //if (filter.DateOfInitaitingProcessTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.DateOfInitaitingProcessTo.Value.Date);

            if (filter.SectorDeputyShip.Any())
                predicate = predicate.And(item => filter.SectorDeputyShip.Contains(item.JobVacancy.SectorId));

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
                );

            return predicate;
        }

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInCompensationStageRequestExcelReport(ExcelReportAppsInCompensationStageRequest filter)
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

            //if (filter.DateOfInitaitingProcessFrom.HasValue) ???
            //    predicate = predicate.And(item => item.Request.Tasks.CreatedDate.Value.Date >= filter.DateOfInitaitingProcessFrom.Value.Date);

            //if (filter.DateOfInitaitingProcessTo.HasValue) ???
            //    predicate = predicate.And(item => itemRequest.Tasks.CreatedDate.Value.Date <= filter.DateOfInitaitingProcessTo.Value.Date);

            return predicate;
        }

        #endregion


        public async Task<ServiceOutput> CustomExportAppsInCompensationStage(CustomExportAppsInCompensationStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInCompensationStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                var data = await _jobApplicationRepository.CustomExportAppsInCompensationStage(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetAppsInCompensationStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetAppsInCompensationStageExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "AppsInCompensationStage", header.ToArray(), colNamesLst.ToArray());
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
