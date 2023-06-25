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

        public VacanciesPostedService(IJobVacancyRepository jobVacancyRepository)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
        }
        public async Task<ServiceOutput> ExportAllVacanciesPostedList(ExcelReportVacanciesPostedRequest model)
        {
            try
            {
                var VacanciesPostedList = new List<List<ExcelReportVacanciesPostedResponse>>();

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


                return GetPaginatedResponse(VacanciesPostedResponseList, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        #region predicate

        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForVacanciesPostedRequest(GetFilterVacanciesPostedRequest filter)
        {
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.StartDatePosting.HasValue && item.EndDatePosting.HasValue
            && item.RequestStatusId == (int)Status.InProgress);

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
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.StartDatePosting.HasValue && item.EndDatePosting.HasValue
            && item.RequestStatusId == (int)Status.InProgress);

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


        public async Task<ServiceOutput> CustomExportVacanciesPosted(CustomExportVacanciesPostedRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetVacanciesPostedExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                var data = await _jobVacancyRepository.CustomVacanciesPostedExport(model);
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

    }
}
