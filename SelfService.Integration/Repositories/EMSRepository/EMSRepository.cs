using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Domain.IntegrationUrls;
using SelfService.Domain.Lookup.EMS;
using SelfService.Integration.Dto;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.EMSRepository
{
    public class EMSRepository : IEMSRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ExternalServicesUrls _externalServicesUrls;
        private readonly string _language;
        private readonly ILogger<EMSRepository> _logger;
        private readonly IRestSharpContainer _restSharpContainer;
        private readonly string _emsSpecialCaseBaseUrl;
        private readonly string _userName;
        private readonly string _password;
        public EMSRepository(ExternalServicesUrls externalServicesUrls,
            ILogger<EMSRepository> logger, IConfiguration configuration, IRestSharpContainer restSharpContainer)
        {
            _externalServicesUrls = externalServicesUrls;
            _logger = logger;
            _configuration = configuration;
            _restSharpContainer = restSharpContainer;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            _emsSpecialCaseBaseUrl = _configuration["ExternalServicesBaseUrls:EMSSpecialCase"];
            _userName = _configuration["BpmEMSCredentials:UserName"];
            _password = _configuration["BpmEMSCredentials:Password"];
        }
        // I Will Enhance URL(string) : move to Appsettings(json)
        public async Task<EmployeeInfo> GetEmployeeInfoById(string id)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Employee/", id);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<EmployeeInfoResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;
            //var manager = await _userRepository.GetAllMyTeamInfo();
            //if (manager != null)
            //{
            //  // result.Response.EmployeeInfo.ManagerId = manager.Select(x => x.Manager.EmployeeId).FirstOrDefault();
            //}

            return result.Response.EmployeeInfo;
        }
        public async Task<LocationInfo> GetLocationInfoById(string id)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Location/Details/", id);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<LocationInfoResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.LocationInfo;
        }
        public async Task<VacancyJobInfo> GetJobInfoByPositionId(string positionId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Vacancy/GetPosition/", positionId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<VacancyJobInfo>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response;
        }
        public async Task<CompensationInfo> GetCompensationInfoByEmployeeId(string employeeId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Compensation/", employeeId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<CompensationInfoResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.CompensationInfo;
        }
        public async Task<EmployeeVacationInfo> GetEmployeeeVacationInfoById(string id)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Employee/Vacation/", id);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<EmployeeVacationInfoResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result?.Response?.EmployeeVacationInfo;
        }
        public async Task<SectionInfo> GetSectionInfoById(string id)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Section/", id);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<SectionInfoResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.SectionInfo;
        }

        public async Task<List<JobVacanciesResponse>> getJobVacancies()
        {
            return new List<JobVacanciesResponse>();
        }

        public async Task<List<EmployeeProfileResponse>> getEmployeeProfile()
        {
            return new List<EmployeeProfileResponse>();
        }

        #region Lookups
        public async Task<List<Lookup>> GetLocations()
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Location/All");
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<LocationLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetLegalEntities()
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/LegalEntities/All");
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<LegalEntityLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetSectorsByLegalEntityId(string legalEntityId)//Sector / Deputyship 
        {
            var url = _externalServicesUrls.EMSGetSectors;
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<SectorLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetGeneralDepartmenetsBySectorId(string sectorId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Divisions/", sectorId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<GeneralDepartmenetLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetDepartmentsByGeneralDepartmenetId(string generalDepartmenetId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Departments/", generalDepartmenetId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<DepartmenetLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetDivisionsByDepartmentId(string departmentId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Sections/", departmentId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<DivisionLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetSectionsByDivisionId(string divisionId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Level5s/", divisionId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<SectionLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<Lookup>> GetUnitsBySectionId(string sectionId)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Level6s/", sectionId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<UnitLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<string>> GetRoleMembers(string roleName)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "EMSUsers/", roleName);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<RoleMemberLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<List<string>> GetGrades()
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "ERPLookup/Grades/All");
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<GradeLookupResponse>>(url, Method.GET, _userName, _password);
            if (!IsValidResponse(result))
                return null;

            return result.Response.Lookup;
        }
        public async Task<Status> AddEmployeeMovement(AddEmployeeMovementDto dto)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Employee/Movement");
            var body = new AddEmployeeMovementBody { AddEmployeeMovementDto = dto };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<Status>>(url, Method.POST, _userName, _password, body);
            if (!IsValidResponse(result))
                return null;

            return result.Response;
        }
        public async Task<AddPositionResponse> AddPosition(AddPositionDto dto)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Vacancy/UpdatePosition");
            var body = new AddPositionBody { AddPositionDto = dto };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<AddPositionResponse>>(url, Method.POST, _userName, _password, body);
            if (!IsValidResponse(result))
                return null;

            return result.Response;
        }
        public async Task<Status> UpdateCompensation(UpdateCompensationDto dto)
        {
            var url = string.Concat(_emsSpecialCaseBaseUrl, "Compensation/Update");
            var body = new UpdateCompensationBody { UpdateCompensationDto = dto };
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<Status>>(url, Method.POST, _userName, _password, body);
            if (!IsValidResponse(result))
                return null;

            return result.Response;
        }

        /// <summary>
        /// Withdraw Request
        /// Terminate Process At Bpm Side Using ProcessId & Business Service Name
        /// </summary>
        /// <param name="terminateProcessBody"></param>
        /// <param name="requestOrder"></param>
        /// <param name="businessServiceName"></param>
        /// <returns></returns>
        public async Task<bool> WithdrawRequest(TerminateProcessBody terminateProcessBody, string requestOrder, string businessServiceName)
        {
            var userName = "Administrator";
            var password = "manage";
            var terminateRq = new TerminateProcessRq
            {
                Body = terminateProcessBody,
                Header = PrepareCommonHeader(businessServiceName, requestOrder)
            };

            var rootRequest = new TerminateProcessRootRequest
            {
                TerminateProcessRq = terminateRq
            };

            var result =
                await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<Status>>(
                    _externalServicesUrls.EMSWithdrawApplicationUrl, Method.POST, userName, password, rootRequest);

            if (!IsValidResponse(result))
                return false;

            return true;
        }

        public async Task<bool> RejectJobApplication(RejectJobApplicationBody rejectJobApplicationBody)
        {
            var userName = "Administrator";
            var password = "manage";
            var result =
                await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<Status>>(
                    _externalServicesUrls.EMSRejectApplicationUrl, Method.POST, userName, password, rejectJobApplicationBody);

            if (!IsValidResponse(result))
                return false;

            return true;
        }


        //public async Task<EmployeeRatingDetailsResponse> GetLatestEmployeeRating(string employeeId)
        //{
        //    var url = string.Concat(_externalServicesUrls.EMSLatestEmployeeRatingUrl, employeeId);
        //    var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<EmployeeRatingDetailsResponse>>(url, Method.GET, "Administrator", "manage");
        //    if (!IsValidResponse(result))
        //        return null;

        //    return result.Response;
        //}



        #endregion

        public async Task<EmployeeLatestRatingResponse> GetLatestEmployeeRating(string employeeId)
        {
            // {{baseUrl}}/LatestRating/:employeeId
            // "http://tstemswmbpm01.myzatca.gov.sa:5555/rad/EMSInternalVacancyExternalServices.REST:EMSVacancy/LatestRating/984" /LatestRating/:employeeId
            var url = string.Concat(_externalServicesUrls.EMSLatestEmployeeRatingUrl, employeeId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<EmployeeLatestRatingResponse>>(url, Method.GET, "Administrator", "manage");
            if (!IsValidResponse(result))
                return null;
            return result.Response;
        }
        public async Task<EmployeeSecondLatestRatingResponse> GetSecondLatestRating(string employeeId)
        {
            var url = string.Concat(_externalServicesUrls.EMSSecondLatestEmployeeRatingUrl, employeeId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<EmployeeSecondLatestRatingResponse>>(url, Method.GET, "Administrator", "manage");
            if (!IsValidResponse(result))
                return null;
            return result.Response;
        }
        public async Task<EmployeesJobTitleResponse> GetEmployeesJobTitles()
        {
            var url = _externalServicesUrls.EmsGetEmployeesJobTitlesUrl;
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<EmployeesJobTitleResponse>>
                (url, Method.GET, _configuration["BpmCredentials:UserName"], _configuration["BpmCredentials:Password"]);
            if (!IsValidResponse(result))
                return null;
            return result.Response;
        }
        public async Task<GetEmployeesByFilteResponse> GetEmployeesByFilter(EmployeeFilter filter)
        {
            var url = _externalServicesUrls.EmsGetEmployeesByFilter;
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<GetEmployeesByFilteResponse>>
                (url, Method.POST, _configuration["BpmCredentials:UserName"], _configuration["BpmCredentials:Password"], filter);
            if (!IsValidResponse(result))
                return null;
            return result.Response;
        }

        #region Helper
        private bool IsValidResponse<T>(EMSResponse<T> emsResponse) where T : class
        {
            if ((emsResponse == null || emsResponse?.Response == null) && (emsResponse?.Errors == null || emsResponse?.Errors?.Count > 0))
            {
                _logger.LogError(string.Join(",", JsonConvert.SerializeObject(emsResponse?.Errors)));
                return false;
            }
            return true;
        }
        private BpmCommonHeader PrepareCommonHeader(string businessServiceName, string requestId = null)
        {
            var requestLanguage = _language == "en" ? "ENGLISH" : "ARABIC";


            var channelId = _configuration["ENVIRONMENT:Current"] == "Development" ? "Dev" : "";

            return new BpmCommonHeader(businessServiceName, "Diwan", channelId: channelId,
                language: requestLanguage, requestId: requestId);
        }
        #endregion

        public async Task<RotationSpecialDashboardResponse> GetRotationSpecialDashboard()
        {
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSResponse<RotationSpecialDashboardResponse>>(_externalServicesUrls.EMSRotationDashboardSwaggerUrl, Method.GET, "Administrator", "manage");
            if (!IsValidResponse(result))
                return null;
            return result.Response;
        }
        
        public async Task<UpdateScoreResponse> UpdateScoreEngine(UpdateScoreBody body)
        {
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<UpdateScoreResponse>
                (_externalServicesUrls.UpdateSocreUrl, Method.POST, _userName, _password, body);
            if (result == null)
                return null;
            return result;
        }

        public async Task<EMSDynamicRolesVacancyDashboardResponse> EMSDynamicRolesVacancyDashboard(string empId)
        {
            var url = string.Concat(_externalServicesUrls.EMSDynamicRolesVacancyDashboard, empId);
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EMSDynamicRolesVacancyDashboardResponse>(url, Method.POST, _userName, _password);
            return result;
        }

        public async Task<ConfigureSLAForProcessResponse> ConfigurationSLAForProcess(ConfigureSLAForProcessBody req)
        {
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<ConfigureSLAForProcessResponse>
                (_externalServicesUrls.ConfigurationSLAForProcess, Method.POST, "Administrator", "manage", req);
            if (result == null)
                return null;
            return result;
        }
        public async Task<object> EMSNotExtendRotation(EMSSendTenureEndingMobilityTeamNotification req)
        {
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<object>
                (_externalServicesUrls.NotExtendRotation, Method.POST, "Administrator", "manage", req);
            if (result == null)
                return null;
            return result;
        }
        public async Task<string> RotationEnginePlanPerparation(RotationPlanDto req)
        {
            //Dictionary<string, string> myDictionary = new Dictionary<string, string>();
            //myDictionary.Add("Content-Type", "application/x-www-form-urlencoded");

            //var result = await _restSharpContainer.SendBasicRequestWithCredentials<dynamic>
            //    (_externalServicesUrls.RotationEnginePlanPreparation, Method.POST, "Administrator", "manage", req, myDictionary);
            //if (result == null)
            //    return null;
            //return result;

            try
            {
                string endPoint = _externalServicesUrls.RotationEnginePlanPreparation;
                var client = new HttpClient();

                var data = new[]
                {
                new KeyValuePair<string, string>("id", req.Id),
                new KeyValuePair<string, string>("config", JsonConvert.SerializeObject(req.Config)),
            };

                var Post = client.PostAsync(endPoint, new FormUrlEncodedContent(data)).GetAwaiter().GetResult();
                var Response = Post.Content.ReadAsStringAsync().Result;
                
                var emsRunTimeObject = new EMSLoggerModel();
                emsRunTimeObject.Model = req;
                emsRunTimeObject.Exception = null;
                _logger.LogError("EMS Log Success Rotation Engine Generate Plan Preparation, BPM Integration " + JsonConvert.SerializeObject(req));
                
                return Response;
            }
            catch (Exception ex)
            {
                var emsRunTimeObject = new EMSLoggerModel();
                emsRunTimeObject.Model = req;
                emsRunTimeObject.Exception = ex;

                _logger.LogError("EMS Log Error Rotation Engine Generate Plan Preparation, BPM Integration " + JsonConvert.SerializeObject(req));
                return null;
            }
        }

        public async Task<EmployeeCareerPathMovmentBPMRespone> GetEmployeeCareerPathMovement(EmployeeCareerPathMovmentRequest reqModel)
        {
            //var urlTest = string.Concat("http://tstemswmbpm01.myzatca.gov.sa:5555/rest/diwanOnlineLayer.diwanPortal.restful.getEmpCareerPath");
            //var url = string.Concat(_emsSpecialCaseBaseUrl, "Employee/getEmpCareerPathRs");
            var url = _externalServicesUrls.EmpCareerPath;
            var result = await _restSharpContainer.SendBasicRequestWithCredentials<EmployeeCareerPathMovmentBPMRespone>(url, Method.POST, _userName, _password, reqModel);
            if (result == null)
                return null;

            return result;
        }
    }
}

