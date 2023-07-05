using LinqKit;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using ServiceStack.Script;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Status = SelfService.Domain.Enum.Status;
using SelfService.Domain.Enum;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService
{
    public class VacanciesRequestedForHiringService :
        ServiceResponse,
        IVacanciesRequestedForHiringService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public VacanciesRequestedForHiringService(IJobVacancyRepository jobVacancyRepository, IEmployeeProfileRepository empProfileRepository)
        {
            _jobVacancyRepository = jobVacancyRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }
        public async Task<ServiceOutput> ExportAllVacanciesRequestedForHiringList (ExcelReportVacanciesReqForHiringRequest model)
        {
            try
            {
                var VacanciesReqForHiringList = new List<List<ExcelReportVacanciesReqForHiringResponse>>();
                List<ExcelReportVacanciesReqForHiringResponse> VacanciesReqForHiringResponse = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        VacanciesReqForHiringResponse = await ExportAllVacanciesRequestedForHiringListForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        VacanciesReqForHiringResponse = await ExportAllVacanciesRequestedForHiringListForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        VacanciesReqForHiringResponse = await ExportAllVacanciesRequestedForHiringListForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        VacanciesReqForHiringResponse = await ExportAllVacanciesRequestedForHiringListForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        VacanciesReqForHiringResponse = await ExportAllVacanciesRequestedForHiringListForDeputyGovernorOfHiringManager(model);
                        break;
                }

                VacanciesReqForHiringList.Add(VacanciesReqForHiringResponse);
                if (VacanciesReqForHiringList[0].Count() > 0)
                {
                    var VacanciesRequestedForHiringExcelSheet = ExcelGeneratorEngine.CreateExcel(VacanciesReqForHiringList, _language);
                    var sheet = VacanciesRequestedForHiringExcelSheet.ToArray();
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

        public async Task<ServiceOutput> GetAllVacanciesRequestedForHiringList(GetFilterVacanciesReqForHiringRequest model)
        {
            try
            {

                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        VacanciesReqForHiring dataHiringManager = await GetAllVacanciesRequestedForHiringListForHiringManager(model);
                        return GetPaginatedResponse(dataHiringManager.Data, dataHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        VacanciesReqForHiring dataHRBP = await GetAllVacanciesRequestedForHiringListForHRBP(model);
                        return GetPaginatedResponse(dataHRBP.Data, dataHRBP.Count, Convert.ToInt32(Math.Ceiling((double)dataHRBP.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        VacanciesReqForHiring dataRecruiter = await GetAllVacanciesRequestedForHiringListForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Data, dataRecruiter.Count, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        VacanciesReqForHiring dataGMOfHiringManager = await GetAllVacanciesRequestedForHiringListForGMOfHiringManager(model);
                        return GetPaginatedResponse(dataGMOfHiringManager.Data, dataGMOfHiringManager.Count, Convert.ToInt32(Math.Ceiling((double)dataGMOfHiringManager.Count / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        VacanciesReqForHiring dataDeputyGovernorOfHiringManager = await GetAllVacanciesRequestedForHiringListForDeputyGovernorOfHiringManager(model);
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

        public async Task<ServiceOutput> CustomExportVacanciesRequestedForHiring(CustomExportVacanciesRequestedForHiringRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetVacanciesRequestedForHiringExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        data = await _jobVacancyRepository.CustomVacanciesRequestedForHiringExportForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobVacancyRepository.CustomVacanciesRequestedForHiringExportForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobVacancyRepository.CustomVacanciesRequestedForHiringExportForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        data = await _jobVacancyRepository.CustomVacanciesRequestedForHiringExportForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        data = await _jobVacancyRepository.CustomVacanciesRequestedForHiringExportForDeputyGovernorOfHiringManager(model);
                        break;
                }
             //   data = await _jobVacancyRepository.CustomVacanciesRequestedForHiringExport(model);
                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetVacanciesRequestedForHiringCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetVacanciesRequestedForHiringCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "VacanciesRequestedForHiring", header.ToArray(), colNamesLst.ToArray());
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

        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForVacanciesRequestedForHiring(GetFilterVacanciesReqForHiringRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.RequestStatusId == (int)Status.Requested);
            //predicate = predicate.And(item => item.RequestPendingOnId == new Guid("43B4F451-12BD-48E8-A34A-27811543266B"));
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

            if (filter.DateRequestFrom.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date >= filter.DateRequestFrom.Value.Date);

            if (filter.DateRequestTo.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date <= filter.DateRequestTo.Value.Date);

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
                || item.HiringMangerEmail.Contains(filter.Search)
                || item.HRBPEmail.Contains(filter.Search));

            return predicate;
        }

        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForVacanciesRequestedForHiringExcelReport(ExcelReportVacanciesReqForHiringRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.RequestStatusId == (int)Status.Requested);
            //predicate = predicate.And(item => item.RequestPendingOnId == new Guid("43B4F451-12BD-48E8-A34A-27811543266B"));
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

            if (filter.DateRequestFrom.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date >= filter.DateRequestFrom.Value.Date);

            if (filter.DateRequestTo.HasValue)
                predicate = predicate.And(item => item.CreatedDate.Value.Date <= filter.DateRequestTo.Value.Date);
            return predicate;
        }

        #endregion

        #region private method
        private async Task<VacanciesReqForHiring> GetAllVacanciesRequestedForHiringListForHiringManager(GetFilterVacanciesReqForHiringRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
              FindPagedAsync(PredicateBuilderFunctionForVacanciesRequestedForHiring(model),
              include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
              orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate),
              skip: (int)model.Skip,
              take: (int)model.Take);

            var VacanciesRequestedForHiringList = (from item in data
                                                   select new GetFilterVacanciesReqForHiringResponse
                                                   {
                                                       Id = item.Id,
                                                       Code = item.Code,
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

                                                       RequestDate =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                       Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.LocationEN : item.LocationAR,

                                                       HiringManagerName = item.HiringMangerEmail.Substring(0, 10),

                                                       HRBPName = item.HRBPEmail.Substring(0, 10),
                                                   }).ToList();

            return new VacanciesReqForHiring { Count= totalCount, Data= VacanciesRequestedForHiringList } ;
        }
        private async Task<VacanciesReqForHiring> GetAllVacanciesRequestedForHiringListForHRBP(GetFilterVacanciesReqForHiringRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
              FindPagedAsync(PredicateBuilderFunctionForVacanciesRequestedForHiring(model),
              include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
              orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate),
              skip: (int)model.Skip,
              take: (int)model.Take);

            var VacanciesRequestedForHiringList = (from item in data
                                                   select new GetFilterVacanciesReqForHiringResponse
                                                   {
                                                       Id = item.Id,
                                                       Code = item.Code,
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

                                                       RequestDate =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                       Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.LocationEN : item.LocationAR,

                                                       HiringManagerName = item.HiringMangerEmail.Substring(0, 10),

                                                       HRBPName = item.HRBPEmail.Substring(0, 10),
                                                   }).ToList();

            return new VacanciesReqForHiring { Count = totalCount, Data = VacanciesRequestedForHiringList };
        }
        private async Task<VacanciesReqForHiring> GetAllVacanciesRequestedForHiringListForRecruiter(GetFilterVacanciesReqForHiringRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
              FindPagedAsync(PredicateBuilderFunctionForVacanciesRequestedForHiring(model),
              include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
              orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate),
              skip: (int)model.Skip,
              take: (int)model.Take);

            var VacanciesRequestedForHiringList = (from item in data
                                                   select new GetFilterVacanciesReqForHiringResponse
                                                   {
                                                       Id = item.Id,
                                                       Code = item.Code,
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

                                                       RequestDate =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                       Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.LocationEN : item.LocationAR,

                                                       HiringManagerName = item.HiringMangerEmail.Substring(0, 10),

                                                       HRBPName = item.HRBPEmail.Substring(0, 10),
                                                   }).ToList();

            return new VacanciesReqForHiring { Count = totalCount, Data = VacanciesRequestedForHiringList };
        }
        private async Task<VacanciesReqForHiring> GetAllVacanciesRequestedForHiringListForGMOfHiringManager(GetFilterVacanciesReqForHiringRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
              FindPagedAsync(PredicateBuilderFunctionForVacanciesRequestedForHiring(model),
              include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
              orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate),
              skip: (int)model.Skip,
              take: (int)model.Take);

            var VacanciesRequestedForHiringList = (from item in data
                                                   select new GetFilterVacanciesReqForHiringResponse
                                                   {
                                                       Id = item.Id,
                                                       Code = item.Code,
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

                                                       RequestDate =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                       Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.LocationEN : item.LocationAR,

                                                       HiringManagerName = item.HiringMangerEmail.Substring(0, 10),

                                                       HRBPName = item.HRBPEmail.Substring(0, 10),
                                                   }).ToList();

            return new VacanciesReqForHiring { Count = totalCount, Data = VacanciesRequestedForHiringList };
        }
        private async Task<VacanciesReqForHiring> GetAllVacanciesRequestedForHiringListForDeputyGovernorOfHiringManager(GetFilterVacanciesReqForHiringRequest model)
        {
            var (totalCount, data) = await _jobVacancyRepository.
              FindPagedAsync(PredicateBuilderFunctionForVacanciesRequestedForHiring(model),
              include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
              orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate),
              skip: (int)model.Skip,
              take: (int)model.Take);

            var VacanciesRequestedForHiringList = (from item in data
                                                   select new GetFilterVacanciesReqForHiringResponse
                                                   {
                                                       Id = item.Id,
                                                       Code = item.Code,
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

                                                       RequestDate =
                                                       Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                       Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                ? item.LocationEN : item.LocationAR,

                                                       HiringManagerName = item.HiringMangerEmail.Substring(0, 10),

                                                       HRBPName = item.HRBPEmail.Substring(0, 10),
                                                   }).ToList();

            return new VacanciesReqForHiring { Count = totalCount, Data = VacanciesRequestedForHiringList };
        }
        private async Task<List<ExcelReportVacanciesReqForHiringResponse>> ExportAllVacanciesRequestedForHiringListForHiringManager(ExcelReportVacanciesReqForHiringRequest model)
        {
           
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesRequestedForHiringExcelReport(model),
            include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
            orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate));

            var VacanciesReqForHiringResponse = (from item in data
                                                 select new ExcelReportVacanciesReqForHiringResponse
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
                                                     RequestDate =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                       ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                       : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                     Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEN : item.LocationAR,

                                                     HiringManagerName = item.HiringMangerEmail,
                                                     HRBPName = item.HRBPEmail,
                                                 }).ToList();
            return VacanciesReqForHiringResponse;
        }
        private async Task<List<ExcelReportVacanciesReqForHiringResponse>> ExportAllVacanciesRequestedForHiringListForHRBP(ExcelReportVacanciesReqForHiringRequest model)
        {

            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesRequestedForHiringExcelReport(model),
            include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
            orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate));

            var VacanciesReqForHiringResponse = (from item in data
                                                 select new ExcelReportVacanciesReqForHiringResponse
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
                                                     RequestDate =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                       ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                       : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                     Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEN : item.LocationAR,

                                                     HiringManagerName = item.HiringMangerEmail,
                                                     HRBPName = item.HRBPEmail,
                                                 }).ToList();
            return VacanciesReqForHiringResponse;
        }
        private async Task<List<ExcelReportVacanciesReqForHiringResponse>> ExportAllVacanciesRequestedForHiringListForRecruiter(ExcelReportVacanciesReqForHiringRequest model)
        {

            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesRequestedForHiringExcelReport(model),
            include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
            orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate));

            var VacanciesReqForHiringResponse = (from item in data
                                                 select new ExcelReportVacanciesReqForHiringResponse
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
                                                     RequestDate =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                       ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                       : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                     Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEN : item.LocationAR,

                                                     HiringManagerName = item.HiringMangerEmail,
                                                     HRBPName = item.HRBPEmail,
                                                 }).ToList();
            return VacanciesReqForHiringResponse;
        }
        private async Task<List<ExcelReportVacanciesReqForHiringResponse>> ExportAllVacanciesRequestedForHiringListForGMOfHiringManager(ExcelReportVacanciesReqForHiringRequest model)
        {

            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesRequestedForHiringExcelReport(model),
            include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
            orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate));

            var VacanciesReqForHiringResponse = (from item in data
                                                 select new ExcelReportVacanciesReqForHiringResponse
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
                                                     RequestDate =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                       ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                       : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                     Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEN : item.LocationAR,

                                                     HiringManagerName = item.HiringMangerEmail,
                                                     HRBPName = item.HRBPEmail,
                                                 }).ToList();
            return VacanciesReqForHiringResponse;
        }
        private async Task<List<ExcelReportVacanciesReqForHiringResponse>> ExportAllVacanciesRequestedForHiringListForDeputyGovernorOfHiringManager(ExcelReportVacanciesReqForHiringRequest model)
        {

            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForVacanciesRequestedForHiringExcelReport(model),
            include: src => src.Include(r => r.Request).Include(p => p.RequestPendingOn),
            orderBy: src => src.OrderByDescending(el => el.Request.CreatedDate));

            var VacanciesReqForHiringResponse = (from item in data
                                                 select new ExcelReportVacanciesReqForHiringResponse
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
                                                     RequestDate =
                                                              Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                       ? item.Request.CreatedDate.ToString("dd MMM yyyy")
                                                                       : item.Request.CreatedDate.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                     Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                              ? item.LocationEN : item.LocationAR,

                                                     HiringManagerName = item.HiringMangerEmail,
                                                     HRBPName = item.HRBPEmail,
                                                 }).ToList();
            return VacanciesReqForHiringResponse;
        }
        #endregion
    }
}
