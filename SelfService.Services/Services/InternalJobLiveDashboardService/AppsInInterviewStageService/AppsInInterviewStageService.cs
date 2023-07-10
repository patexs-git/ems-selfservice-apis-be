using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using ServiceStack;
using SelfService.Services.Services.EMS.Dto;
using AutoMapper;
using MoreLinq;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Domain.Enum;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService
{
    public class AppsInInterviewStageService :
        ServiceResponse,
        IAppsInInterviewStageService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly Language _language;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IMapper _mapper;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public AppsInInterviewStageService(IJobApplicationRepository jobApplicationRepository, IJobVacancyRepository jobVacancyRepository, IMapper mapper, IEmployeeProfileRepository empProfileRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _jobVacancyRepository = jobVacancyRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
            _mapper = mapper;
            _empProfileRepository = empProfileRepository;

        }
        public async Task<ServiceOutput> GetFilterAppsInInterviewStageList(GetFilterAppsInInterviewStageRequest model)
        {
            try
            {
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInInterviewStage dataRecruiter = await GetFilterAppsInInterviewStageListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                }
                return GetResponse(null, "ERR_INT_54", false);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> ExportAllAppsInInterviewStageList(ExcelReportAppsInInterviewStageRequest model)
        {
            try
            {
                var AppsInInterviewStageList = new List<List<ExcelReportAppsInInterviewStageResponse>>();
                List<ExcelReportAppsInInterviewStageResponse> AppsInInterviewStageRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        AppsInInterviewStageRequest = await ExcelReportAppsInInterviewStageForRecruiter(model);
                        break;
                }
                AppsInInterviewStageList.Add(AppsInInterviewStageRequest);
                if (AppsInInterviewStageList[0].Count() > 0)
                {
                    var JobApplicationsExcelSheet = ExcelGeneratorEngine.CreateExcel(AppsInInterviewStageList, _language);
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
        public async Task<ServiceOutput> CustomExportRecruitersNameAppsInInterviewStage(CustomExportRecruitersNameAppsInInterviewStageRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);

                var dBDictionaryValue = LiveDashboardCustomData.GetAppsInInterviewStageExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
               
                List < dynamic > data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobApplicationRepository.CustomExportAppsInInterviewStageExportForRecruiter(model);
                        break;
                }

                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetAppsInInterviewStageCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetAppsInInterviewStageCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "RecruitersNameAppsInInterviewStage", header.ToArray(), colNamesLst.ToArray());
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
        public async Task<ServiceOutput> GetAllRecruitersNameAppsInInterviewStageList()
        {
            var recruiterLst = _jobVacancyRepository.GetAll().Where(x => x.Recruiter != null).DistinctBy(x => x.Recruiter).ToList();

            var data = _mapper.Map<List<JobVacancy>, List<RecruitersNameListResponse>>(recruiterLst);

            if (recruiterLst == null)
                return GetResponse(null, null, false);

            return GetResponse(data);
        }

        #region predicate
        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInInterviewStageRequest(GetFilterAppsInInterviewStageRequest filter)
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

            // for build only to be able testing 
            if (filter.RecruiterName.Any())
                predicate = predicate.And(item => filter.RecruiterName.Contains(item.JobVacancy.Recruiter));

            if (filter.SLAStatus != "0")
                predicate = predicate.And(item => filter.SLAStatus.Contains(item.SlaStatusId.ToString()));

            //if (filter.InterviewStatus.Any()) ??
            //    predicate = predicate.And(item => filter.SLAStatus.Contains(item.InterviewStatusId.ToString()));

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
                || item.LocationEn.Contains(filter.Search)
                || item.LocationAr.Contains(filter.Search)
                || item.SlaStatusEn.Contains(filter.Search)
                || item.SlaStatusAr.Contains(filter.Search)
                // for build only to be able testing 
                || item.JobVacancy.Recruiter.Contains(filter.Search)
                //|| item.RecruiterEn.Contains(filter.Search) ??
                //|| item.RecruiterAr.Contains(filter.Search)
                //|| item.InterviewStatusEn.Contains(filter.Search)
                //|| item.InterviewStatusAr.Contains(filter.Search)
                );

            return predicate;
        }
        private Expression<Func<Entities.Entities.JobApplication, bool>> PredicateAppsInInterviewStageRequestExcelReport(ExcelReportAppsInInterviewStageRequest filter)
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
        private async Task<AppsInInterviewStage> GetFilterAppsInInterviewStageListForRecruiter(GetFilterAppsInInterviewStageRequest model)
        {
            var (totalCount, data) = await _jobApplicationRepository.FindPagedAsync(PredicateAppsInInterviewStageRequest(model),
                          include: src => src.Include(j => j.JobVacancy).
                          Include(j => j.JobApplicationInterview).
                          //ThenInclude(j => j.JobApplicationInterview).
                          Include(j => j.Request).ThenInclude(t => t.Tasks),
                          //orderBy: src => src.OrderByDescending(el => el.Request.Tasks.CreatedDate),
                          skip: (int)model.Skip,
                          take: (int)model.Take);

            var AppsInInterviewStageList = (from item in data
                                            select new GetFilterAppsInInterviewStageResponse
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

                                                //InterviewStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                //? item.InterviewStatusEn
                                                //: item.InterviewStatusAr,

                                                //need to be review with haddad
                                                //JobApplicationInterviewDto =
                                                ////item.JobApplicationInterview,
                                                //.TimeInterview.Date.ToString(),
                                                //(item.JobApplicationInterview.JobApplication.JobApplicationInterview.TimeInterview.ToString() != null &&
                                                //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                //? "Set" :
                                                //(item.JobApplicationInterview.TimeInterview.ToString() == null &&
                                                //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower())
                                                //? "Not Set" :
                                                //(item.JobApplicationInterview.TimeInterview.ToString() != null &&
                                                //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                //? "محدد" :
                                                //(item.JobApplicationInterview.TimeInterview.ToString() == null &&
                                                //Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.Ar.ToString().ToLower())
                                                //? "غير محدد" : null,

                                                SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn
                                                  : item.SlaStatusAr,
                                            }).ToList();

            return new AppsInInterviewStage { Count = totalCount, Data = AppsInInterviewStageList };
        }
        private async Task<List<ExcelReportAppsInInterviewStageResponse>> ExcelReportAppsInInterviewStageForRecruiter(ExcelReportAppsInInterviewStageRequest model)
        {
            var data = await _jobApplicationRepository.FindAllAsync(PredicateAppsInInterviewStageRequestExcelReport(model),
                include: src => src.Include(j => j.JobVacancy),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

            var AppsInInterviewStageRequest = (from item in data
                                               select new ExcelReportAppsInInterviewStageResponse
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

                                                   //InterviewStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   //? item.InterviewStatusEn
                                                   //: item.InterviewStatusAr,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                  ? item.SlaStatusEn
                                                  : item.SlaStatusAr,
                                               }).ToList();

            return AppsInInterviewStageRequest;
        }
        #endregion

    }
}
