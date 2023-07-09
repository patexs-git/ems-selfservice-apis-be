using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using ServiceStack;
using ServiceStack.Script;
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
using Status = SelfService.Domain.Enum.Status;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService
{
    public class VacanciesPostedService :
         ServiceResponse,
        IVacanciesPostedService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public VacanciesPostedService(IJobVacancyRepository jobVacancyRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }
        public async Task<ServiceOutput> ExportAllVacanciesPostedList(ExcelReportVacanciesPostedRequest model)
        {
            try
            {
                var VacanciesPostedList = new List<List<ExcelReportVacanciesPostedResponse>>();

                List<ExcelReportVacanciesPostedResponse> VacanciesPostedRequest = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        VacanciesPostedRequest = await ExportAllVacanciesPostedListForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        VacanciesPostedRequest = await ExportAllVacanciesPostedListForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        VacanciesPostedRequest = await ExportAllVacanciesPostedListForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        VacanciesPostedRequest = await ExportAllVacanciesPostedListForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        VacanciesPostedRequest = await ExportAllVacanciesPostedListForDeputyGovernorOfHiringManager(model);
                        break;
                }

                VacanciesPostedList.Add(VacanciesPostedRequest);
                if (VacanciesPostedList[0].Count() > 0)
                {
                    var VacanciesPostedExcelSheet = ExcelGeneratorEngine.CreateExcel(VacanciesPostedList, _language);
                    var sheet = VacanciesPostedExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);
                    return GetResponse(sheetBase64);
                    //return GetResponse(VacanciesPostedList);
                }
                return GetResponse(null, "SUCCESS_14");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetFilterVacanciesPostedList(GetFilterVacanciesPostedRequest model)
        {
            try
            {
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        VacanciesPosted dataHiringManager = await GetFilterVacanciesPostedListForHiringManager(model);
                        return GetPaginatedResponse(dataHiringManager.Data, dataHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        VacanciesPosted dataHRBP = await GetFilterVacanciesPostedListForHRBP(model);
                        return GetPaginatedResponse(dataHRBP.Data, dataHRBP.Count, Convert.ToInt32(Math.Ceiling((double)dataHRBP.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        VacanciesPosted dataRecruiter = await GetFilterVacanciesPostedListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        VacanciesPosted dataGMOfHiringManager = await GetFilterVacanciesPostedListForGMOfHiringManager(model);
                        return GetPaginatedResponse(dataGMOfHiringManager.Data, dataGMOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataGMOfHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        VacanciesPosted dataDeputyGovernorOfHiringManager = await GetFilterVacanciesPostedListForDeputyGovernorOfHiringManager(model);
                        return GetPaginatedResponse(dataDeputyGovernorOfHiringManager.Data, dataDeputyGovernorOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataDeputyGovernorOfHiringManager.Count / model.Take)));
                        break;
                }

                return GetResponse(null, "ERR_INT_54", false);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        public async Task<ServiceOutput> CustomExportVacanciesPosted(CustomExportVacanciesPostedRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetVacanciesPostedExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        data = await _jobVacancyRepository.CustomVacanciesPostedExportForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobVacancyRepository.CustomVacanciesPostedExportForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobVacancyRepository.CustomVacanciesPostedExportForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        data = await _jobVacancyRepository.CustomVacanciesPostedExportForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        data = await _jobVacancyRepository.CustomVacanciesPostedExportForDeputyGovernorOfHiringManager(model);
                        break;
                }
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetVacanciesPostedCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetVacanciesPostedCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "VacanciesPosted", header.ToArray(), colNamesLst.ToArray());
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

        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForVacanciesPostedRequest(GetFilterVacanciesPostedRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.StartDatePosting.HasValue && item.EndDatePosting.HasValue
            && item.RequestStatusId == (int)Status.InProgress);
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

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobTitleCode));

            if (filter.Sector.Any())
                predicate = predicate.And(item => filter.Sector.Contains(item.SectorCode));

            if (filter.DateOfPostingFrom.HasValue && filter.DateOfPostingTo.HasValue)
                predicate = predicate.And(item => item.StartDatePosting.Value.Date >= filter.DateOfPostingFrom.Value.Date
                && item.StartDatePosting.Value.Date <= filter.DateOfPostingTo.Value.Date);

            if (filter.DateOfCloseFrom.HasValue && filter.DateOfCloseTo.HasValue)
                predicate = predicate.And(item => item.EndDatePosting.Value.Date >= filter.DateOfCloseFrom.Value.Date
                && item.EndDatePosting.Value.Date <= filter.DateOfCloseTo.Value.Date);

            //if (filter.DateOfPostingFrom.HasValue)
            //    predicate = predicate.Or(item => item.StartDatePosting.Value.Date >= filter.DateOfPostingFrom.Value.Date);

            //if (filter.DateOfPostingTo.HasValue)
            //    predicate = predicate.Or(item => item.StartDatePosting.Value.Date <= filter.DateOfPostingTo.Value.Date);

            //if (filter.DateOfCloseFrom.HasValue)
            //    predicate = predicate.Or(item => item.EndDatePosting.Value.Date >= filter.DateOfCloseFrom.Value.Date);

            //if (filter.DateOfCloseTo.HasValue)
            //    predicate = predicate.Or(item => item.EndDatePosting.Value.Date <= filter.DateOfCloseTo.Value.Date);

            if (filter.PostingStatus != "0")
                predicate = predicate.And(item => filter.PostingStatus.Contains(item.PostingStatusId.ToString()));

            //if (string.IsNullOrWhiteSpace(filter.PostingStatus))
            //    predicate = predicate.And(item => filter.PostingStatus.Contains(item.PostingStatusEN)
            //    || filter.PostingStatus.Contains(item.PostingStatusAR));

            // search actions
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item => item.Title.Contains(filter.Search)
               || item.JobTitleEN.Contains(filter.Search)
               || item.JobTitleAR.Contains(filter.Search)
                || item.Code.Contains(filter.Search)
                || item.SectorEN.Contains(filter.Search)
                || item.SectorAR.Contains(filter.Search)
                || item.GeneralDepartmentEN.Contains(filter.Search)
                || item.GeneralDepartmentAR.Contains(filter.Search)
                || item.DepartmentAR.Contains(filter.Search)
                || item.DepartmentEN.Contains(filter.Search)
                || item.LocationEN.Contains(filter.Search)
                || item.LocationAR.Contains(filter.Search)
                || item.HRBPEmail.Contains(filter.Search)
                || item.PostingStatusEN.Contains(filter.Search)
                || item.PostingStatusAR.Contains(filter.Search)
                || item.SlaStatusEN.Contains(filter.Search)
                || item.SlaStatusAR.Contains(filter.Search)
                );

            return predicate;
        }

        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForVacanciesPostedExcelReport(ExcelReportVacanciesPostedRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.StartDatePosting.HasValue && item.EndDatePosting.HasValue
            && item.RequestStatusId == (int)Status.InProgress);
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

            if (filter.Position.Any())
                predicate = predicate.And(item => filter.Position.Contains(item.JobTitleEN)
                    || filter.Position.Contains(item.JobTitleAR));

            if (!string.IsNullOrWhiteSpace(filter.Location))
                predicate = predicate.And(item => filter.Location.Contains(item.LocationEN)
                || filter.Location.Contains(item.LocationAR));

            //if (filter.DateOfPosting.HasValue)
            //    predicate = predicate.And(item => item.StartDatePosting.Value.Date >= filter.DateOfPosting.Value.Date);

            //if (filter.DateOfClose.HasValue)
            //    predicate = predicate.And(item => item.EndDatePosting.Value.Date <= filter.DateOfClose.Value.Date);

            if (filter.DateOfPostingFrom.HasValue && filter.DateOfPostingTo.HasValue)
                predicate = predicate.And(item => item.StartDatePosting.Value.Date >= filter.DateOfPostingFrom.Value.Date
                && item.StartDatePosting.Value.Date <= filter.DateOfPostingTo.Value.Date);

            if (filter.DateOfCloseFrom.HasValue && filter.DateOfCloseTo.HasValue)
                predicate = predicate.And(item => item.EndDatePosting.Value.Date >= filter.DateOfCloseFrom.Value.Date
                && item.EndDatePosting.Value.Date <= filter.DateOfCloseTo.Value.Date);

            return predicate;
        }

        #endregion

        #region private method
        private async Task<VacanciesPosted> GetFilterVacanciesPostedListForHiringManager(GetFilterVacanciesPostedRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
                               FindPagedAsync(PredicateBuilderFunctionForVacanciesPostedRequest(model),
                               orderBy: src => src.OrderByDescending(el => el.StartDatePosting),
                               skip: (int)model.Skip,
                               take: (int)model.Take);

            var VacanciesPostedResponseList = (from item in data
                                               select new GetFilterVacanciesPostedResponse
                                               {
                                                   Id = item.Id,
                                                   Code = item.Code,

                                                   StatusCode = "IN_PROGRESS",
                                                   Position = item.JobTitleCode != null ?
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.Code + " - " + item.JobTitleEN
                                                   : item.Code + " - " + item.JobTitleAR
                                                   : null,
                                                   SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEN : item.SectorAR,

                                                   GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.DepartmentEN : item.DepartmentAR,

                                                   Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.LocationEN : item.LocationAR,

                                                   HRBPName = item.HRBPEmail.Substring(0, item.HRBPEmail.IndexOf('@')),

                                                   PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.PostingStatusEN : item.PostingStatusAR,

                                                   StartPostingDate = item.StartDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   EndingPostingDate = item.EndDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,


                                                   //item.SlaStatusId==,
                                               }).ToList();

            return new VacanciesPosted { Count = totalCount, Data = VacanciesPostedResponseList };
        }
        private async Task<VacanciesPosted> GetFilterVacanciesPostedListForHRBP(GetFilterVacanciesPostedRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
                                  FindPagedAsync(PredicateBuilderFunctionForVacanciesPostedRequest(model),
                                  orderBy: src => src.OrderByDescending(el => el.StartDatePosting),
                                  skip: (int)model.Skip,
                                  take: (int)model.Take);

            var VacanciesPostedResponseList = (from item in data
                                               select new GetFilterVacanciesPostedResponse
                                               {
                                                   Id = item.Id,
                                                   Code = item.Code,

                                                   StatusCode = "IN_PROGRESS",
                                                   Position = item.JobTitleCode != null ?
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.Code + " - " + item.JobTitleEN
                                                   : item.Code + " - " + item.JobTitleAR
                                                   : null,
                                                   SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEN : item.SectorAR,

                                                   GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.DepartmentEN : item.DepartmentAR,

                                                   Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.LocationEN : item.LocationAR,

                                                   HRBPName = item.HRBPEmail.Substring(0, item.HRBPEmail.IndexOf('@')),

                                                   PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.PostingStatusEN : item.PostingStatusAR,

                                                   StartPostingDate = item.StartDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   EndingPostingDate = item.EndDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,


                                                   //item.SlaStatusId==,
                                               }).ToList();

            return new VacanciesPosted { Count = totalCount, Data = VacanciesPostedResponseList };
        }
        private async Task<VacanciesPosted> GetFilterVacanciesPostedListForRecruiter(GetFilterVacanciesPostedRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
                                 FindPagedAsync(PredicateBuilderFunctionForVacanciesPostedRequest(model),
                                 orderBy: src => src.OrderByDescending(el => el.StartDatePosting),
                                 skip: (int)model.Skip,
                                 take: (int)model.Take);

            var VacanciesPostedResponseList = (from item in data
                                               select new GetFilterVacanciesPostedResponse
                                               {
                                                   Id = item.Id,
                                                   Code = item.Code,

                                                   StatusCode = "IN_PROGRESS",
                                                   Position = item.JobTitleCode != null ?
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.Code + " - " + item.JobTitleEN
                                                   : item.Code + " - " + item.JobTitleAR
                                                   : null,
                                                   SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEN : item.SectorAR,

                                                   GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.DepartmentEN : item.DepartmentAR,

                                                   Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.LocationEN : item.LocationAR,

                                                   HRBPName = item.HRBPEmail.Substring(0, item.HRBPEmail.IndexOf('@')),

                                                   PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.PostingStatusEN : item.PostingStatusAR,

                                                   StartPostingDate = item.StartDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   EndingPostingDate = item.EndDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,


                                                   //item.SlaStatusId==,
                                               }).ToList();

            return new VacanciesPosted { Count = totalCount, Data = VacanciesPostedResponseList };
        }
        private async Task<VacanciesPosted> GetFilterVacanciesPostedListForGMOfHiringManager(GetFilterVacanciesPostedRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
                                    FindPagedAsync(PredicateBuilderFunctionForVacanciesPostedRequest(model),
                                    orderBy: src => src.OrderByDescending(el => el.StartDatePosting),
                                    skip: (int)model.Skip,
                                    take: (int)model.Take);

            var VacanciesPostedResponseList = (from item in data
                                               select new GetFilterVacanciesPostedResponse
                                               {
                                                   Id = item.Id,
                                                   Code = item.Code,

                                                   StatusCode = "IN_PROGRESS",
                                                   Position = item.JobTitleCode != null ?
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.Code + " - " + item.JobTitleEN
                                                   : item.Code + " - " + item.JobTitleAR
                                                   : null,
                                                   SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEN : item.SectorAR,

                                                   GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.DepartmentEN : item.DepartmentAR,

                                                   Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.LocationEN : item.LocationAR,

                                                   HRBPName = item.HRBPEmail.Substring(0, item.HRBPEmail.IndexOf('@')),

                                                   PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.PostingStatusEN : item.PostingStatusAR,

                                                   StartPostingDate = item.StartDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   EndingPostingDate = item.EndDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,


                                                   //item.SlaStatusId==,
                                               }).ToList();

            return new VacanciesPosted { Count = totalCount, Data = VacanciesPostedResponseList };
        }
        private async Task<VacanciesPosted> GetFilterVacanciesPostedListForDeputyGovernorOfHiringManager(GetFilterVacanciesPostedRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
                               FindPagedAsync(PredicateBuilderFunctionForVacanciesPostedRequest(model),
                               orderBy: src => src.OrderByDescending(el => el.StartDatePosting),
                               skip: (int)model.Skip,
                               take: (int)model.Take);

            var VacanciesPostedResponseList = (from item in data
                                               select new GetFilterVacanciesPostedResponse
                                               {
                                                   Id = item.Id,
                                                   Code = item.Code,

                                                   StatusCode = "IN_PROGRESS",
                                                   Position = item.JobTitleCode != null ?
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.Code + " - " + item.JobTitleEN
                                                   : item.Code + " - " + item.JobTitleAR
                                                   : null,
                                                   SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.SectorEN : item.SectorAR,

                                                   GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.DepartmentEN : item.DepartmentAR,

                                                   Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.LocationEN : item.LocationAR,

                                                   HRBPName = item.HRBPEmail.Substring(0, item.HRBPEmail.IndexOf('@')),

                                                   PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.PostingStatusEN : item.PostingStatusAR,

                                                   StartPostingDate = item.StartDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   EndingPostingDate = item.EndDatePosting.HasValue ?
                                                            Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                            ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                                            item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                                            : null,

                                                   SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,


                                                   //item.SlaStatusId==,
                                               }).ToList();

            return new VacanciesPosted { Count = totalCount, Data = VacanciesPostedResponseList };
        }
        private async Task<List<ExcelReportVacanciesPostedResponse>> ExportAllVacanciesPostedListForHiringManager(ExcelReportVacanciesPostedRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesPostedExcelReport(model),
                 orderBy: src => src.OrderByDescending(el => el.StartDatePosting));

            var VacanciesPostedRequest = (from item in data
                                          select new ExcelReportVacanciesPostedResponse
                                          {
                                              Position = item.JobTitleCode != null ?
                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.Code + " - " + item.JobTitleEN
                                              : item.Code + " - " + item.JobTitleAR
                                              : null,

                                              SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SectorEN : item.SectorAR,

                                              GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                              Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.DepartmentEN : item.DepartmentAR,

                                              Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.LocationEN : item.LocationAR,

                                              HRBPName = item.HRBPEmail,

                                              PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.PostingStatusEN : item.PostingStatusAR,

                                              StartPostingDate = item.StartDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              EndingPostingDate = item.EndDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,
                                          }).ToList();
            return VacanciesPostedRequest;
        }
        private async Task<List<ExcelReportVacanciesPostedResponse>> ExportAllVacanciesPostedListForHRBP(ExcelReportVacanciesPostedRequest model)
        {

            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesPostedExcelReport(model),
                   orderBy: src => src.OrderByDescending(el => el.StartDatePosting));

            var VacanciesPostedRequest = (from item in data
                                          select new ExcelReportVacanciesPostedResponse
                                          {
                                              Position = item.JobTitleCode != null ?
                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.Code + " - " + item.JobTitleEN
                                              : item.Code + " - " + item.JobTitleAR
                                              : null,

                                              SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SectorEN : item.SectorAR,

                                              GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                              Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.DepartmentEN : item.DepartmentAR,

                                              Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.LocationEN : item.LocationAR,

                                              HRBPName = item.HRBPEmail,

                                              PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.PostingStatusEN : item.PostingStatusAR,

                                              StartPostingDate = item.StartDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              EndingPostingDate = item.EndDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,
                                          }).ToList();
            return VacanciesPostedRequest;
        }
        private async Task<List<ExcelReportVacanciesPostedResponse>> ExportAllVacanciesPostedListForRecruiter(ExcelReportVacanciesPostedRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesPostedExcelReport(model),
                            orderBy: src => src.OrderByDescending(el => el.StartDatePosting));

            var VacanciesPostedRequest = (from item in data
                                          select new ExcelReportVacanciesPostedResponse
                                          {
                                              Position = item.JobTitleCode != null ?
                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.Code + " - " + item.JobTitleEN
                                              : item.Code + " - " + item.JobTitleAR
                                              : null,

                                              SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SectorEN : item.SectorAR,

                                              GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                              Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.DepartmentEN : item.DepartmentAR,

                                              Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.LocationEN : item.LocationAR,

                                              HRBPName = item.HRBPEmail,

                                              PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.PostingStatusEN : item.PostingStatusAR,

                                              StartPostingDate = item.StartDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              EndingPostingDate = item.EndDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,
                                          }).ToList();
            return VacanciesPostedRequest;
        }
        private async Task<List<ExcelReportVacanciesPostedResponse>> ExportAllVacanciesPostedListForGMOfHiringManager(ExcelReportVacanciesPostedRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesPostedExcelReport(model),
                            orderBy: src => src.OrderByDescending(el => el.StartDatePosting));

            var VacanciesPostedRequest = (from item in data
                                          select new ExcelReportVacanciesPostedResponse
                                          {
                                              Position = item.JobTitleCode != null ?
                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.Code + " - " + item.JobTitleEN
                                              : item.Code + " - " + item.JobTitleAR
                                              : null,

                                              SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SectorEN : item.SectorAR,

                                              GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                              Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.DepartmentEN : item.DepartmentAR,

                                              Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.LocationEN : item.LocationAR,

                                              HRBPName = item.HRBPEmail,

                                              PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.PostingStatusEN : item.PostingStatusAR,

                                              StartPostingDate = item.StartDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              EndingPostingDate = item.EndDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,
                                          }).ToList();
            return VacanciesPostedRequest;
        }
        private async Task<List<ExcelReportVacanciesPostedResponse>> ExportAllVacanciesPostedListForDeputyGovernorOfHiringManager(ExcelReportVacanciesPostedRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesPostedExcelReport(model),
                            orderBy: src => src.OrderByDescending(el => el.StartDatePosting));

            var VacanciesPostedRequest = (from item in data
                                          select new ExcelReportVacanciesPostedResponse
                                          {
                                              Position = item.JobTitleCode != null ?
                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                              ? item.Code + " - " + item.JobTitleEN
                                              : item.Code + " - " + item.JobTitleAR
                                              : null,

                                              SectorDeputyShip = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SectorEN : item.SectorAR,

                                              GeneralDepartment = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                              Department = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.DepartmentEN : item.DepartmentAR,

                                              Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.LocationEN : item.LocationAR,

                                              HRBPName = item.HRBPEmail,

                                              PostingStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.PostingStatusEN : item.PostingStatusAR,

                                              StartPostingDate = item.StartDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.StartDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.StartDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              EndingPostingDate = item.EndDatePosting.HasValue ?
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.EndDatePosting.Value.ToString("dd MMM yyyy") :
                                           item.EndDatePosting.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE"))
                                           : null,

                                              SLAStatus = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.SlaStatusEN : item.SlaStatusAR,
                                          }).ToList();
            return VacanciesPostedRequest;
        }
        #endregion


    }
}
