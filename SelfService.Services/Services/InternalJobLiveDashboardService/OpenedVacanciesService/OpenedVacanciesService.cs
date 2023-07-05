using AutoMapper;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using RestSharp.Extensions;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.LiveDashboardDto;
using SelfService.Domain.DTO.OverviewDashboardDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.CustomExport.LiveDashboard;
using SelfService.Services.Helpers.EMS.CustomExport.OverviewDashboard;
using SelfService.Services.Services.AdminDashboard.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using SelfService.Services.Services.JobInternal.DTO;
using SelfService.Services.Services.SelfServicesService.Dto;
using ServiceStack.Script;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.Entities;
using Youxel.EntityFramework;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Status = SelfService.Domain.Enum.Status;


namespace SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService
{
    public class OpenedVacanciesService :
        ServiceResponse,
        IOpenedVacanciesService

    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IMapper _mapper;
        private readonly Language _language;
        private readonly IEmployeeProfileRepository _empProfileRepository;

        public OpenedVacanciesService(
            IJobVacancyRepository jobVacancyRepository,
            IMapper mapper,
            IEmployeeProfileRepository empProfileRepository
            ) 
        {
            _jobVacancyRepository = jobVacancyRepository;
            _mapper = mapper;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
            _empProfileRepository = empProfileRepository;
        }

        #region Statistics Data
        //public async Task<ServiceOutput> GetFilterOpenedVacanciesList(GetFilterOpenedVacanciesRequest model)
        //{
        //    #region static data 
        //    var data = new List<GetFilterOpenedVacanciesResponse>() {
        //    new GetFilterOpenedVacanciesResponse
        //    {
        //        position= "it",
        //        Level1= "test",
        //        Level2= "test",
        //        Level3= "test",
        //        StartDate = DateTime.Now,
        //        Location = "Egypt"
        //    },
        //    new GetFilterOpenedVacanciesResponse
        //    {
        //        position= "developer",
        //        Level1= "test",
        //        Level2= "test",
        //        Level3= "test",
        //        StartDate = DateTime.Now,
        //        Location = "KSA"
        //    },
        //    new GetFilterOpenedVacanciesResponse
        //    {
        //        position= "manager",
        //        Level1= "test",
        //        Level2= "test",
        //        Level3= "test",
        //        StartDate = DateTime.Now,
        //        Location = "Abha"
        //    }};
        //    #endregion
        //    var totalCount = data.Count();
        //    return GetPaginatedResponse(data, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));

        //}

        //public async Task<ServiceOutput> ExportAllOpenedVacanciesList(ExcelReportOpenedVacanciesRequest model)
        //{
        //    try
        //    {
        //        #region static data 
        //        var data = new List<GetFilterOpenedVacanciesResponse>() {
        //    new GetFilterOpenedVacanciesResponse
        //    {
        //        position= "it",
        //        Level1= "test",
        //        Level2= "test",
        //        Level3= "test",
        //        StartDate = DateTime.Now,
        //        Location = "Egyot"
        //    },
        //    new GetFilterOpenedVacanciesResponse
        //    {
        //        position= "developer",
        //        Level1= "test",
        //        Level2= "test",
        //        Level3= "test",
        //        StartDate = DateTime.Now,
        //        Location = "KSA"
        //    },
        //    new GetFilterOpenedVacanciesResponse
        //    {
        //        position= "manager",
        //        Level1= "test",
        //        Level2= "test",
        //        Level3= "test",
        //        StartDate = DateTime.Now,
        //        Location = "Abha"
        //    }};
        //        #endregion
        //        var totalCount = data.Count();
        //        var x = new List<List<GetFilterOpenedVacanciesResponse>>();
        //        x.Add(data);

        //        if (totalCount > 0)
        //        {
        //            var OpenedVacanciesExcelSheet = ExcelGeneratorEngine.CreateExcel(x, _language);
        //            var sheet = OpenedVacanciesExcelSheet.ToArray();
        //            var sheetBase64 = Convert.ToBase64String(sheet);
        //            return GetResponse(sheetBase64);
        //        }
        //        return GetResponse(null, "SUCCESS_14");
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        #endregion

        #region Data from db
        public async Task<ServiceOutput> GetFilterOpenedVacanciesList(GetFilterOpenedVacanciesRequest model)
        {
            try
            {
                switch (model.RoleCode)
                            {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        Tuple<List<GetFilterOpenedVacanciesResponse>, int> dataHiringManager =await GetOpenedVacanciesForHiringManager(model);
                        return GetPaginatedResponse(dataHiringManager.Item1, dataHiringManager.Item2, Convert.ToInt32(Math.Ceiling((double)dataHiringManager.Item2 / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        Tuple<List<GetFilterOpenedVacanciesResponse>, int> dataHRBP = await GetOpenedVacanciesForHRBP(model);
                        return GetPaginatedResponse(dataHRBP.Item1, dataHRBP.Item2, Convert.ToInt32(Math.Ceiling((double)dataHRBP.Item2 / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        Tuple<List<GetFilterOpenedVacanciesResponse>, int> dataRecruiter = await GetOpenedVacanciesForRecruiter(model);
                        return GetPaginatedResponse(dataRecruiter.Item1, dataRecruiter.Item2, Convert.ToInt32(Math.Ceiling((double)dataRecruiter.Item2 / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        Tuple<List<GetFilterOpenedVacanciesResponse>, int> dataGMOfHiringManager = await GetOpenedVacanciesForGMOfHiringManager(model);
                        return GetPaginatedResponse(dataGMOfHiringManager.Item1, dataGMOfHiringManager.Item2, Convert.ToInt32(Math.Ceiling((double)dataGMOfHiringManager.Item2 / model.Take)));
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        Tuple<List<GetFilterOpenedVacanciesResponse>, int> dataDeputyGovernorOfHiringManager = await GetOpenedVacanciesForDeputyGovernorOfHiringManager(model);
                        return GetPaginatedResponse(dataDeputyGovernorOfHiringManager.Item1, dataDeputyGovernorOfHiringManager.Item2, Convert.ToInt32(Math.Ceiling((double)dataDeputyGovernorOfHiringManager.Item2 / model.Take)));
                        break;
                }
              
                return GetResponse(null, "ERR_INT_54", false);
            }
        
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> ExportAllOpenedVacanciesList(ExcelReportOpenedVacanciesRequest model)
        {
            try
            {
                var OpenedVacanciesList = new List<List<ExcelReportOpenedVacanciesResponse>>();
                var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
                orderBy: src => src.OrderByDescending(el => el.CreatedDate));

                List<ExcelReportOpenedVacanciesResponse> OpenedVacanciesResponse = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        OpenedVacanciesResponse =await ExportAllOpenedVacanciesListForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        OpenedVacanciesResponse = await ExportAllOpenedVacanciesListForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        OpenedVacanciesResponse = await ExportAllOpenedVacanciesListForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        OpenedVacanciesResponse = await ExportAllOpenedVacanciesListForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        OpenedVacanciesResponse = await ExportAllOpenedVacanciesListForDeputyGovernorOfHiringManager(model);
                        break;
                }
                OpenedVacanciesList.Add(OpenedVacanciesResponse);

                if (OpenedVacanciesList[0].Count() > 0)
                {
                    var AppsInSecurityClearanceStageExcelSheet = ExcelGeneratorEngine.CreateExcel(OpenedVacanciesList, _language);
                    var sheet = AppsInSecurityClearanceStageExcelSheet.ToArray();
                    var sheetBase64 = Convert.ToBase64String(sheet);

                    return GetResponse(sheetBase64);
                }

                return GetResponse(null, "SUCCESS_14");

            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> CustomExportAllOpenedVacanciesList(CustomExportAllOpenedVacanciesRequest model)
        {
            try
            {
                if (model.NumColom.Count == 0)
                    return GetResponse(null, "ERR_EMS_52", false);
                var dBDictionaryValue = LiveDashboardCustomData.GetOpenedVacanciesCustomExportDBDictionary().Where(x => model.NumColom.Contains(x.Key)).Select(x => x.Value).ToList();
                model.dataCustomeLst = dBDictionaryValue.Select(x => x.QueryName).ToList();
                List<dynamic> data = null;
                switch (model.RoleCode)
                {
                    case PendingOnVacancyLiveDashboard.HiringManager:
                        data = await _jobVacancyRepository.CustomOpenedVacanciesExportForHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.HRBP:
                        data = await _jobVacancyRepository.CustomOpenedVacanciesExportForHRBP(model);
                        break;
                    case PendingOnVacancyLiveDashboard.Recruiter:
                        data = await _jobVacancyRepository.CustomOpenedVacanciesExportForRecruiter(model);
                        break;
                    case PendingOnVacancyLiveDashboard.GMOfHiringManager:
                        data = await _jobVacancyRepository.CustomOpenedVacanciesExportForGMOfHiringManager(model);
                        break;
                    case PendingOnVacancyLiveDashboard.DeputyGovernorOfHiringManager:
                        data = await _jobVacancyRepository.CustomOpenedVacanciesExportForDeputyGovernorOfHiringManager(model);
                        break;
                }

                List<string> colNamesLst = dBDictionaryValue.Select(x => x.ColumName).ToList();

                List<string> header = _language == Language.En ?
                    LiveDashboardCustomData.GetOpenedVacanciesCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameEn).ToList() :
                    LiveDashboardCustomData.GetOpenedVacanciesCustomExportHeadersDictionary().Where(x => colNamesLst.Contains(x.Key)).Select(x => x.Value.NameAr).ToList();

                byte[] requestsExcelSheet = ExcelGeneratorEngine.WriteToExcel(data, "OpenedVacancies", header.ToArray(), colNamesLst.ToArray());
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


        #endregion

        #region private method
        private async Task<Tuple<List<GetFilterOpenedVacanciesResponse>, int>> GetOpenedVacanciesForHiringManager(GetFilterOpenedVacanciesRequest filter)
        {

            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateBuilderFunctionForOpenedVacanciesRequest(filter),
                                  orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                                  skip: (int)filter.Skip,
                                  take: (int)filter.Take); ;
            var openedVacanciesResponseList = (from item in data
                                               select new GetFilterOpenedVacanciesResponse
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

                                                   GeneralDepartment =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.DepartmentEN : item.DepartmentAR,

                                                   StartDate =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.StartDate.Value.ToString("dd MMM yyyy") :
                                                   item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                   Location =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.LocationEN : item.LocationAR
                                               }).ToList();
            return Tuple.Create(openedVacanciesResponseList, totalCount);
        }
        private async Task<Tuple<List<GetFilterOpenedVacanciesResponse>, int>> GetOpenedVacanciesForHRBP(GetFilterOpenedVacanciesRequest filter)
        {

            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateBuilderFunctionForOpenedVacanciesRequest(filter),
                                  orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                                  skip: (int)filter.Skip,
                                  take: (int)filter.Take); ;
            var openedVacanciesResponseList = (from item in data
                                               select new GetFilterOpenedVacanciesResponse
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

                                                   GeneralDepartment =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.DepartmentEN : item.DepartmentAR,

                                                   StartDate =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.StartDate.Value.ToString("dd MMM yyyy") :
                                                   item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                   Location =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.LocationEN : item.LocationAR
                                               }).ToList();
            return Tuple.Create(openedVacanciesResponseList, totalCount);
        }
        private async Task<Tuple<List<GetFilterOpenedVacanciesResponse>, int>> GetOpenedVacanciesForRecruiter(GetFilterOpenedVacanciesRequest filter)
        {

            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateBuilderFunctionForOpenedVacanciesRequest(filter),
                                  orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                                  skip: (int)filter.Skip,
                                  take: (int)filter.Take); ;
            var openedVacanciesResponseList = (from item in data
                                               select new GetFilterOpenedVacanciesResponse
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

                                                   GeneralDepartment =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.DepartmentEN : item.DepartmentAR,

                                                   StartDate =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.StartDate.Value.ToString("dd MMM yyyy") :
                                                   item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                   Location =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.LocationEN : item.LocationAR
                                               }).ToList();
            return Tuple.Create(openedVacanciesResponseList, totalCount);
        }
        private async Task<Tuple<List<GetFilterOpenedVacanciesResponse>, int>> GetOpenedVacanciesForGMOfHiringManager(GetFilterOpenedVacanciesRequest filter)
        {

            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateBuilderFunctionForOpenedVacanciesRequest(filter),
                                  orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                                  skip: (int)filter.Skip,
                                  take: (int)filter.Take); ;
            var openedVacanciesResponseList = (from item in data
                                               select new GetFilterOpenedVacanciesResponse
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

                                                   GeneralDepartment =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.DepartmentEN : item.DepartmentAR,

                                                   StartDate =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.StartDate.Value.ToString("dd MMM yyyy") :
                                                   item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                   Location =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.LocationEN : item.LocationAR
                                               }).ToList();
            return Tuple.Create(openedVacanciesResponseList, totalCount);
        }
        private async Task<Tuple<List<GetFilterOpenedVacanciesResponse>, int>> GetOpenedVacanciesForDeputyGovernorOfHiringManager(GetFilterOpenedVacanciesRequest filter)
        {

            var (totalCount, data) = await _jobVacancyRepository.FindPagedAsync(PredicateBuilderFunctionForOpenedVacanciesRequest(filter),
                                  orderBy: src => src.OrderByDescending(el => el.CreatedDate),
                                  skip: (int)filter.Skip,
                                  take: (int)filter.Take); ;
            var openedVacanciesResponseList = (from item in data
                                               select new GetFilterOpenedVacanciesResponse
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

                                                   GeneralDepartment =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.GeneralDepartmentEN : item.GeneralDepartmentAR,

                                                   Department =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.DepartmentEN : item.DepartmentAR,

                                                   StartDate =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.StartDate.Value.ToString("dd MMM yyyy") :
                                                   item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                   Location =
                                                   Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                   ? item.LocationEN : item.LocationAR
                                               }).ToList();
            return Tuple.Create(openedVacanciesResponseList, totalCount);
        }
        private async Task<List<ExcelReportOpenedVacanciesResponse>> ExportAllOpenedVacanciesListForHiringManager(ExcelReportOpenedVacanciesRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
             orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            List<ExcelReportOpenedVacanciesResponse> OpenedVacanciesResponse = (from item in data
                                       select new ExcelReportOpenedVacanciesResponse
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

                                           StartDate =
                                           Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                           ? item.StartDate.Value.ToString("dd MMM yyyy") : item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                           Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                    ? item.LocationEN : item.LocationAR
                                       }).ToList();
            return OpenedVacanciesResponse;

        }
        private async Task<List<ExcelReportOpenedVacanciesResponse>> ExportAllOpenedVacanciesListForHRBP(ExcelReportOpenedVacanciesRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
             orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            List<ExcelReportOpenedVacanciesResponse> OpenedVacanciesResponse = (from item in data
                                                                                select new ExcelReportOpenedVacanciesResponse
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

                                                                                    StartDate =
                                                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                    ? item.StartDate.Value.ToString("dd MMM yyyy") : item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                                                    Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                             ? item.LocationEN : item.LocationAR
                                                                                }).ToList();
            return OpenedVacanciesResponse;

        }
        private async Task<List<ExcelReportOpenedVacanciesResponse>> ExportAllOpenedVacanciesListForRecruiter(ExcelReportOpenedVacanciesRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
             orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            List<ExcelReportOpenedVacanciesResponse> OpenedVacanciesResponse = (from item in data
                                                                                select new ExcelReportOpenedVacanciesResponse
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

                                                                                    StartDate =
                                                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                    ? item.StartDate.Value.ToString("dd MMM yyyy") : item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                                                    Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                             ? item.LocationEN : item.LocationAR
                                                                                }).ToList();
            return OpenedVacanciesResponse;

        }
        private async Task<List<ExcelReportOpenedVacanciesResponse>> ExportAllOpenedVacanciesListForGMOfHiringManager(ExcelReportOpenedVacanciesRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
             orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            List<ExcelReportOpenedVacanciesResponse> OpenedVacanciesResponse = (from item in data
                                                                                select new ExcelReportOpenedVacanciesResponse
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

                                                                                    StartDate =
                                                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                    ? item.StartDate.Value.ToString("dd MMM yyyy") : item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                                                    Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                             ? item.LocationEN : item.LocationAR
                                                                                }).ToList();
            return OpenedVacanciesResponse;

        }
        private async Task<List<ExcelReportOpenedVacanciesResponse>> ExportAllOpenedVacanciesListForDeputyGovernorOfHiringManager(ExcelReportOpenedVacanciesRequest model)
        {
            var data = await _jobVacancyRepository.FindAllAsync(PredicateBuilderFunctionForOpenedVacanciesExcelReport(model),
             orderBy: src => src.OrderByDescending(el => el.CreatedDate));
            List<ExcelReportOpenedVacanciesResponse> OpenedVacanciesResponse = (from item in data
                                                                                select new ExcelReportOpenedVacanciesResponse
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

                                                                                    StartDate =
                                                                                    Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                    ? item.StartDate.Value.ToString("dd MMM yyyy") : item.StartDate.Value.ToString("dd MMM yyyy", new CultureInfo("ar-AE")),

                                                                                    Location = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower()
                                                                                             ? item.LocationEN : item.LocationAR
                                                                                }).ToList();
            return OpenedVacanciesResponse;

        }

        #endregion
        #region predicate
        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForOpenedVacanciesRequest(GetFilterOpenedVacanciesRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.RequestStatusId == (int)Status.New);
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

            if (filter.Location.Any())
                predicate = predicate.And(item => filter.Location.Contains(item.LocationCode));

            if (filter.Sector.Any())
                predicate = predicate.And(item => filter.Sector.Contains(item.SectorCode));

            if (filter.CreatedDateFrom.HasValue)
                predicate = predicate.And(item => item.StartDate.Value.Date >= filter.CreatedDateFrom.Value);

            if (filter.CreatedDateTo.HasValue)
                    predicate = predicate.And(item => item.StartDate.Value.Date <= filter.CreatedDateTo.Value);
            // search actions
            if (!string.IsNullOrWhiteSpace(filter.Search))
                predicate = predicate.And(item => item.Title.Contains(filter.Search)
               || item.JobTitleEN.Contains(filter.Search)
               || item.JobTitleAR.Contains(filter.Search)
                || item.Code.Contains(filter.Search)
                || item.LocationAR.Contains(filter.Search)
                || item.LocationEN.Contains(filter.Search) 
                || item.SectorAR.Contains(filter.Search) 
                || item.SectorEN.Contains(filter.Search) 
                || item.GeneralDepartmentAR.Contains(filter.Search) 
                || item.GeneralDepartmentEN.Contains(filter.Search) 
                || item.DepartmentAR.Contains(filter.Search) 
                || item.DepartmentEN.Contains(filter.Search) 
                );

            return predicate;
        }
        private Expression<Func<JobVacancy, bool>> PredicateBuilderFunctionForOpenedVacanciesExcelReport(ExcelReportOpenedVacanciesRequest filter)
        {
            var emp = _empProfileRepository.Get(x => x.EmployeeEmail == filter.UserEmail);
            var predicate = PredicateBuilder.New<JobVacancy>(true);
            predicate = predicate.And(item => item.RequestStatusId == (int)Status.New);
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

            if (filter.CreatedDateFrom.HasValue)
                predicate = predicate.And(item => item.StartDate >= filter.CreatedDateFrom.Value);

            if (filter.CreatedDateTo.HasValue)
                predicate = predicate.And(item => item.StartDate <= filter.CreatedDateTo.Value);

            return predicate;
        }
        #endregion


      
    }
}
