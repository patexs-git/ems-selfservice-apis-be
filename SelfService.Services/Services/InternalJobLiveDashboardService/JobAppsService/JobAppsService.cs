using SelfService.Domain.Abstraction;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using System.Linq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using System.Globalization;
using LinqKit;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Helpers;
using System.Collections.Generic;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Domain.Enum;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService
{
    public class JobAppsService :
       ServiceResponse,
       IJobAppsService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public JobAppsService(IJobApplicationRepository jobApplicationRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
             ? Language.En
             : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }

        public async Task<ServiceOutput> ExportAllJobApplicationsList(ExcelReportJobApplicationsRequest model)
        {
            try
            {
                var JobApplicationsList = new List<List<ExcelReportJobApplicationsResponse>>();
                List<ExcelReportJobApplicationsResponse> JobApplicationsRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        JobApplicationsRequest = await ExcelReportJobApplicationsListForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        JobApplicationsRequest = await ExcelReportJobApplicationsListForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        JobApplicationsRequest = await ExcelReportJobApplicationsListForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        JobApplicationsRequest = await ExcelReportJobApplicationsListForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        JobApplicationsRequest = await ExcelReportJobApplicationsListForDeputyGovernorOfHiringManager(model);
                        break;
                }
          
                JobApplicationsList.Add(JobApplicationsRequest);
                if (JobApplicationsList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(JobApplicationsList, _language);
                    var sheet = JobApplicationsExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(JobApplicationsList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetFilterJobApplicationsList(GetFilterJobApplicationsRequest model)
        {
            try
            {
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        JobApplications dataHiringManager = await GetFilterJobApplicationsListForHiringManager(model);
                        return GetPaginatedResponse(dataHiringManager.Data, dataHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        JobApplications dataHRBP = await GetFilterJobApplicationsListForHRBP(model);
                        return GetPaginatedResponse(dataHRBP.Data, dataHRBP.Count, Convert.ToInt32(Math.Ceiling((double)dataHRBP.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        JobApplications dataRecruiter = await GetFilterJobApplicationsListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        JobApplications dataGMOfHiringManager = await GetFilterJobApplicationsListForGMOfHiringManager(model);
                        return GetPaginatedResponse(dataGMOfHiringManager.Data, dataGMOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataGMOfHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        JobApplications dataDeputyGovernorOfHiringManager = await GetFilterJobApplicationsListForDeputyGovernorOfHiringManager(model);
                        return GetPaginatedResponse(dataDeputyGovernorOfHiringManager.Data, dataDeputyGovernorOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataDeputyGovernorOfHiringManager.Count / model.Take)));
                        break;
                }

                return GetResponse(null, "ERR_INT_54", false);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> CustomExportJobApplications(CustomExportJobApplicationsRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetJobApplicationsExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        data = await _jobApplicationRepository.CustomJobApplicationsExportForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobApplicationRepository.CustomJobApplicationsExportForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobApplicationRepository.CustomJobApplicationsExportForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        data = await _jobApplicationRepository.CustomJobApplicationsExportForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        data = await _jobApplicationRepository.CustomJobApplicationsExportForDeputyGovernorOfHiringManager(model);
                        break;
                }

                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetJobApplicationsCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetJobApplicationsCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "JobApplications", header.ToArray(), colNamesLst.ToArray());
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

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateBuilderFunctionForJobApplicationsRequest(GetFilterJobApplicationsRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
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

            if (filter.Sector.Any())
                predicate = predicate.And(item => filter.Sector.Contains(item.JobVacancy.SectorCode));

            if (filter.DateOfApplicationFrom.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date >= filter.DateOfApplicationFrom.Value.Date);

            if (filter.DateOfApplicationTo.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date <= filter.DateOfApplicationTo.Value.Date);

            if (filter.EndingPostingDateFrom.HasValue)
                predicate = predicate.And(item => item.JobVacancy.EndDatePosting.Value.Date >= filter.EndingPostingDateFrom.Value.Date);

            if (filter.EndingPostingDateTo.HasValue)
                predicate = predicate.And(item => item.JobVacancy.EndDatePosting.Value.Date <= filter.EndingPostingDateTo.Value.Date);

            //search actions
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item => item.JobVacancy.Title.Contains(filter.Search)
               || item.JobVacancy.JobTitleEN.Contains(filter.Search)
               || item.JobVacancy.JobTitleAR.Contains(filter.Search)
                || item.JobVacancy.Code.Contains(filter.Search)
                #region levels in vacancy
                || item.JobVacancy.SectorEN.Contains(filter.Search)
                || item.JobVacancy.SectorAR.Contains(filter.Search)
                #endregion

                #region Current levels for employee worked int it 
                || item.SectorEn.Contains(filter.Search)
                || item.SectorAr.Contains(filter.Search)
                #endregion

                || item.JobVacancy.LocationAR.Contains(filter.Search)
                || item.JobVacancy.LocationEN.Contains(filter.Search)
                || item.EmployeeCode.Contains(filter.Search)
                || item.EmployeeNameEn.Contains(filter.Search)
                || item.EmployeeNameAr.Contains(filter.Search)
                || item.LocationEn.Contains(filter.Search)
                || item.LocationAr.Contains(filter.Search)
                || item.SlaStatusEn.Contains(filter.Search)
                || item.SlaStatusAr.Contains(filter.Search)
                );

            return predicate;
        }

        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateBuilderFunctionForOpenedVacanciesExcelReport(ExcelReportJobApplicationsRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<Entities.Entities.JobApplication>(true);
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

            if (filter.DateOfApplicationFrom.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date >= filter.DateOfApplicationFrom.Value.Date);

            if (filter.DateOfApplicationTo.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date <= filter.DateOfApplicationTo.Value.Date);

            return predicate;
        }

        #endregion

        #region private method
        private async Task<JobApplications> GetFilterJobApplicationsListForHiringManager(GetFilterJobApplicationsRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateBuilderFunctionForJobApplicationsRequest(model),
                 include: src => src.Include(j => j.JobVacancy),
                 orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                 skip: (int)model.Skip,
                 take: (int)model.Take);

            var jobApplicationResponseList = (from item in data
                                              select new GetFilterJobApplicationsResponse
                                              {
                                                  Id = item.Id,
                                                  VacancyId = item.JobVacancy.Id,
                                                  Code = item.JobVacancy.Code,

                                                  Position =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                  : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

                                                  SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                  Location =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                  EmployeeId = item.EmployeeCode,

                                                  EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                                  CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                                  EndingPostingDate = item.JobVacancy.EndDatePosting.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                                  SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn : item.SlaStatusAr,
                                              }).ToList();
            return new JobApplications { Count = totalCount, Data = jobApplicationResponseList };
        }
        private async Task<JobApplications> GetFilterJobApplicationsListForHRBP(GetFilterJobApplicationsRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateBuilderFunctionForJobApplicationsRequest(model),
                    include: src => src.Include(j => j.JobVacancy),
                    orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                    skip: (int)model.Skip,
                    take: (int)model.Take);

            var jobApplicationResponseList = (from item in data
                                              select new GetFilterJobApplicationsResponse
                                              {
                                                  Id = item.Id,
                                                  VacancyId = item.JobVacancy.Id,
                                                  Code = item.JobVacancy.Code,

                                                  Position =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                  : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

                                                  SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                  Location =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                  EmployeeId = item.EmployeeCode,

                                                  EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                                  CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                                  EndingPostingDate = item.JobVacancy.EndDatePosting.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                                  SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn : item.SlaStatusAr,
                                              }).ToList();
            return new JobApplications { Count = totalCount, Data = jobApplicationResponseList };
        }
        private async Task<JobApplications> GetFilterJobApplicationsListForRecruiter(GetFilterJobApplicationsRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateBuilderFunctionForJobApplicationsRequest(model),
               include: src => src.Include(j => j.JobVacancy),
               orderBy: src => src.OrderByDescending(el => el.CreatedDate),
               skip: (int)model.Skip,
               take: (int)model.Take);

            var jobApplicationResponseList = (from item in data
                                              select new GetFilterJobApplicationsResponse
                                              {
                                                  Id = item.Id,
                                                  VacancyId = item.JobVacancy.Id,
                                                  Code = item.JobVacancy.Code,

                                                  Position =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                  : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

                                                  SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                  Location =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                  EmployeeId = item.EmployeeCode,

                                                  EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                                  CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                                  EndingPostingDate = item.JobVacancy.EndDatePosting.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                                  SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn : item.SlaStatusAr,
                                              }).ToList();
            return new JobApplications { Count = totalCount, Data = jobApplicationResponseList };
        }
        private async Task<JobApplications> GetFilterJobApplicationsListForGMOfHiringManager(GetFilterJobApplicationsRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateBuilderFunctionForJobApplicationsRequest(model),
                include: src => src.Include(j => j.JobVacancy),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                skip: (int)model.Skip,
                take: (int)model.Take);

            var jobApplicationResponseList = (from item in data
                                              select new GetFilterJobApplicationsResponse
                                              {
                                                  Id = item.Id,
                                                  VacancyId = item.JobVacancy.Id,
                                                  Code = item.JobVacancy.Code,

                                                  Position =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                  : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

                                                  SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                  Location =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                  EmployeeId = item.EmployeeCode,

                                                  EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                                  CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                                  EndingPostingDate = item.JobVacancy.EndDatePosting.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                                  SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn : item.SlaStatusAr,
                                              }).ToList();
            return new JobApplications { Count = totalCount, Data = jobApplicationResponseList };
        }
        private async Task<JobApplications> GetFilterJobApplicationsListForDeputyGovernorOfHiringManager(GetFilterJobApplicationsRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateBuilderFunctionForJobApplicationsRequest(model),
                 include: src => src.Include(j => j.JobVacancy),
                 orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                 skip: (int)model.Skip,
                 take: (int)model.Take);

            var jobApplicationResponseList = (from item in data
                                              select new GetFilterJobApplicationsResponse
                                              {
                                                  Id = item.Id,
                                                  VacancyId = item.JobVacancy.Id,
                                                  Code = item.JobVacancy.Code,

                                                  Position =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleEN
                                                  : item.JobVacancy.Code + " - " + item.JobVacancy.JobTitleAR,

                                                  SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.SectorEN : item.JobVacancy.SectorAR,

                                                  Location =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.LocationEN : item.JobVacancy.LocationAR,

                                                  EmployeeId = item.EmployeeCode,

                                                  EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                                  CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                                  EndingPostingDate = item.JobVacancy.EndDatePosting.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                                  SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn : item.SlaStatusAr,
                                              }).ToList();
            return new JobApplications { Count = totalCount, Data = jobApplicationResponseList };
        }
        private async Task<List<ExcelReportJobApplicationsResponse>> ExcelReportJobApplicationsListForHiringManager(ExcelReportJobApplicationsRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
           include: src => src.Include(j => j.JobVacancy),
           orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var JobApplicationsRequest = (from item in data
                                          select new ExcelReportJobApplicationsResponse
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

                                              EmployeeId = item.EmployeeCode,

                                              EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                              CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                              EndingPostingDate = item.JobVacancy.CreatedDate.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.SlaStatusEn : item.SlaStatusAr,
                                          }).ToList();
            return JobApplicationsRequest;
        }
        private async Task<List<ExcelReportJobApplicationsResponse>> ExcelReportJobApplicationsListForHRBP(ExcelReportJobApplicationsRequest model)
        {

            var data = await _jobApplicationRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
            include: src => src.Include(j => j.JobVacancy),
            orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var JobApplicationsRequest = (from item in data
                                          select new ExcelReportJobApplicationsResponse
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

                                              EmployeeId = item.EmployeeCode,

                                              EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                              CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                              EndingPostingDate = item.JobVacancy.CreatedDate.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.SlaStatusEn : item.SlaStatusAr,
                                          }).ToList();
            return JobApplicationsRequest;
        }
        private async Task<List<ExcelReportJobApplicationsResponse>> ExcelReportJobApplicationsListForRecruiter(ExcelReportJobApplicationsRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
         include: src => src.Include(j => j.JobVacancy),
         orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var JobApplicationsRequest = (from item in data
                                          select new ExcelReportJobApplicationsResponse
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

                                              EmployeeId = item.EmployeeCode,

                                              EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                              CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                              EndingPostingDate = item.JobVacancy.CreatedDate.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.SlaStatusEn : item.SlaStatusAr,
                                          }).ToList();
            return JobApplicationsRequest;
        }
        private async Task<List<ExcelReportJobApplicationsResponse>> ExcelReportJobApplicationsListForGMOfHiringManager(ExcelReportJobApplicationsRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
            include: src => src.Include(j => j.JobVacancy),
            orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var JobApplicationsRequest = (from item in data
                                          select new ExcelReportJobApplicationsResponse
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

                                              EmployeeId = item.EmployeeCode,

                                              EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                              CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                              EndingPostingDate = item.JobVacancy.CreatedDate.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.SlaStatusEn : item.SlaStatusAr,
                                          }).ToList();
            return JobApplicationsRequest;
        }
        private async Task<List<ExcelReportJobApplicationsResponse>> ExcelReportJobApplicationsListForDeputyGovernorOfHiringManager(ExcelReportJobApplicationsRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
            include: src => src.Include(j => j.JobVacancy),
            orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var JobApplicationsRequest = (from item in data
                                          select new ExcelReportJobApplicationsResponse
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

                                              EmployeeId = item.EmployeeCode,

                                              EmployeeName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.EmployeeNameEn
                                                  : item.EmployeeNameAr,

                                              CurrentLevel1 =
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  && item.SectorId != null
                                                  ? item.SectorEn
                                                  : item.SectorAr,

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

                                              EndingPostingDate = item.JobVacancy.CreatedDate.HasValue ?
                                                  Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", null) :
                                                  item.JobVacancy.CreatedDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                  : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.SlaStatusEn : item.SlaStatusAr,
                                          }).ToList();
            return JobApplicationsRequest;
        }
        #endregion



    }
}
