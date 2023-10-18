using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Database;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Helpers;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSFlowsDashboardService
{
    public class EMSFlowsDashboardService : ServiceResponse, IEMSFlowsDashboardService
    {
        private readonly IEMSTransferProcessDashboardRepositoy _emsTransferProcessDashboardRepositoy;
        private readonly IEMSTempAssignmentRequestsDashboardsRepository _emsTempAssignRepository;
        private readonly IEMSExceptionalTransferRequestsDashboardsRepository _emsExceptionalTransferRequestsDashboardsRepository;
        private readonly IEMSRotationExtensionRequestsDashboardRepository _emsRotationExtensionRequestsDashboardRepository;
        private readonly IEMSMobilityFillVacancyRepository _emsMobilityFillVacancyRepository;
        private readonly IEMSRotationCandidateRepository _emsRotationCandidateRepository;
        private readonly IEMSRotationCandidateDestinationRepository _emsRotationCandidateDestinationRepository;
        private readonly IIRequestRepository _RequestRepository;
        private readonly IEMSRotationRequestRepository _emsRotationFlowRepository;
        public EMSFlowsDashboardService(
           IEMSTransferProcessDashboardRepositoy emsTransferProcessDashboardRepositoy,
           IEMSTempAssignmentRequestsDashboardsRepository emsTempAssignRepository,
           IEMSExceptionalTransferRequestsDashboardsRepository emsExceptionalTransferRequestsDashboardsRepository,
           IEMSRotationExtensionRequestsDashboardRepository emsRotationExtensionRequestsDashboardRepository,
           IEMSMobilityFillVacancyRepository emsMobilityFillVacancyRepository,
           IEMSRotationCandidateRepository emsRotationCandidateRepository,
           IIRequestRepository RequestRepository,
           IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository,
           IEMSRotationRequestRepository emsRotationFlowRepository)
        {
            _emsTransferProcessDashboardRepositoy = emsTransferProcessDashboardRepositoy;
            _emsTempAssignRepository = emsTempAssignRepository;
            _emsExceptionalTransferRequestsDashboardsRepository = emsExceptionalTransferRequestsDashboardsRepository;
            _emsRotationExtensionRequestsDashboardRepository = emsRotationExtensionRequestsDashboardRepository;
            _emsMobilityFillVacancyRepository = emsMobilityFillVacancyRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _RequestRepository = RequestRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _emsRotationFlowRepository = emsRotationFlowRepository;
        }

        #region Main Method
        public async Task<ServiceOutput> GetRequestsBasedStatus(FlowsDashboardRequest request)
        {
            List<FlowsBasedStatusResponse> result = new List<FlowsBasedStatusResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetStatusResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetStatusResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.ExceptionalTransfer):

                    result = await GetStatusResponseExceptionalTransfer(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationExtension):

                    result = await GetStatusResponseRotationExtension(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.FillingVacancy):

                    result = await GetStatusResponseFillVacancy(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationProcess):

                    result = await GetStatusResponseRotationProcess(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedGrade(FlowsDashboardRequest request)
        {
            List<FlowsBasedGradeResponse> result = new List<FlowsBasedGradeResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetGradeResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetGradeResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.ExceptionalTransfer):

                    result = await GetGradeResponseExceptionalTransfer(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationExtension):

                    result = await GetGradeResponseRotationExtension(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.FillingVacancy):

                    result = await GetGradeResponseFillingVacancy(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationProcess):

                    result = await GetGradeResponseRotationProcess(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedJobTitle(FlowsDashboardRequest request)
        {
            List<FlowsBasedJobTitleResponse> result = new List<FlowsBasedJobTitleResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetJobTitleResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetJobTitleResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.ExceptionalTransfer):
                    result = await GetJobTitleResponseExceptionalTransfer(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationExtension):
                    result = await GetJobTitleResponseRotationExtension(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.FillingVacancy):
                    result = await GetJobTitleResponseFillingVacancy(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.RotationProcess):
                    result = await GetJobTitleResponseRotationProcess(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedSector(FlowsDashboardRequest request)
        {
            List<FlowsBasedSectorResponse> result = new List<FlowsBasedSectorResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetSectorResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetSectorResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.ExceptionalTransfer):

                    result = await GetSectorResponseExceptionalTransfer(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.RotationExtension):

                    result = await GetSectorResponseRotationExtension(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.FillingVacancy):

                    result = await GetSectorResponseFillingVacancy(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationProcess):

                    result = await GetSectorResponseRotationProcess(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedYear(FlowsBasedYearRequest request)
        {
            List<FlowsBasedYearResponse> result = new List<FlowsBasedYearResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetYearResponseTransferProcess(processId, request.FromYear, request.ToYear);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetYearResponseTempAssignment(processId, request.FromYear, request.ToYear);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.ExceptionalTransfer):

                    result = await GetYearResponseExceptionalTransfer(request.FromYear, request.ToYear);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.RotationExtension):

                    result = await GetYearResponseRotationExtension(request.FromYear, request.ToYear);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.FillingVacancy):

                    result = await GetYearResponseFillingVacancy(request.FromYear, request.ToYear);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
               
                case var processId when (processId == ServicesTypes.RotationProcess):

                    result = await GetYearResponseRotationProcess(request.FromYear, request.ToYear);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedLocation(FlowsDashboardRequest request)
        {
            List<FlowsBasedLocationResponse> result = new List<FlowsBasedLocationResponse>();
            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TemporaryAssignment):
                    
                    result = await GetLocationResponseTemporaryAss(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationExtension):

                    result = await GetLocationResponseRotationExtension(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedFinanicalImapact(FlowsDashboardRequest request)
        {
            List<FlowsBasedFinanicalImapctResponse> result = new List<FlowsBasedFinanicalImapctResponse>();
            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetFinancialImpactResponseTransferProcess(request.FromDate, request.ToDate);
                    if (result.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.ExceptionalTransfer):

                    result = await GetFinancialImpactResponseExceptionTransfer(request.FromDate, request.ToDate);
                    if (result?.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.FillingVacancy):

                    result = await GetFinancialImpactResponseFillingVacancy(request.FromDate, request.ToDate);
                    if (result?.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.RotationProcess):

                    result = await GetFinancialImpactResponseRotationProcess(request.FromDate, request.ToDate);
                    if (result?.Count() == 0)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetRequestsBasedSourceDestination(FlowsDashboardRequest request)
        {
            List<FlowsBasedSourceDestinationResponse> result = new List<FlowsBasedSourceDestinationResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetSourceDestResponseTransferProcess(request.FromDate, request.ToDate);
                    if (result == null)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.ExceptionalTransfer):

                    result = await GetSourceDestResponseExceptionalTransfer(request.FromDate, request.ToDate);
                    if (result == null)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.FillingVacancy):

                    result = await GetSourceDestResponseFillingVacancy(request.FromDate, request.ToDate);
                    if (result == null)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.RotationProcess):

                    result = await GetSourceDestResponseRotationProcess(request.FromDate, request.ToDate);
                    if (result == null)
                        return GetResponse(null, "ERR_EMS_Internal_47", false);

                    return GetResponse(result);
            }
            return GetResponse(null, "ERR_EMS_Internal_47", false);
        }
        public async Task<ServiceOutput> GetDropDownYears(Guid processType)
        {
            List<int> result = new List<int>();

            switch (processType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):
                    result = _emsTransferProcessDashboardRepositoy.GetYears();
                    if (!result.Any())
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.TemporaryAssignment):
                    result = _emsTempAssignRepository.GetYears();
                    if (!result.Any())
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.ExceptionalTransfer):
                    result = _emsExceptionalTransferRequestsDashboardsRepository.GetYears();
                    if (!result.Any())
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    return GetResponse(result);
               
                case var processId when (processId == ServicesTypes.RotationExtension):
                    result = _emsRotationExtensionRequestsDashboardRepository.GetYears();
                    if (!result.Any())
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.FillingVacancy):
                    result = _emsMobilityFillVacancyRepository.GetYears();
                    if (!result.Any())
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    return GetResponse(result);
                
                case var processId when (processId == ServicesTypes.RotationProcess):
                    result = _RequestRepository.GetYears();
                    if (!result.Any())
                        return GetResponse(null, "ERR_EMS_Internal_47", false);
                    return GetResponse(result);
            }
            return null;
        }
        #endregion

        #region Requests Based On Status
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcessByStatus(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Requests.Status.Id)
                .Select(g => new FlowsBasedStatusResponse
                {
                    StatusId = g.Key,
                    StatusAR = g.FirstOrDefault().Requests.Status.NameAr,
                    StatusEN = g.FirstOrDefault().Requests.Status.NameEn,
                    CountOfReuqests = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTempAssignRepository.GetRequestsOfTemporaryAssignByStatus(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Requests.Status.Id)
                .Select(g => new FlowsBasedStatusResponse
                {
                    StatusId = g.Key,
                    StatusAR = g.FirstOrDefault().Requests.Status.NameAr,
                    StatusEN = g.FirstOrDefault().Requests.Status.NameEn,
                    CountOfReuqests = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransferByStatus(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Requests.StatusId)
               .Select(g => new FlowsBasedStatusResponse
               {
                   StatusId = g.Key,
                   StatusAR = g.FirstOrDefault().Requests.Status.NameAr,
                   StatusEN = g.FirstOrDefault().Requests.Status.NameEn,
                   CountOfReuqests = g.Count()
               });

            return result.ToList();
        }
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseRotationExtension(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtension(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Requests.StatusId)
               .Select(g => new FlowsBasedStatusResponse
               {
                   StatusId = g.Key,
                   StatusAR = g.FirstOrDefault().Requests.Status.NameAr,
                   StatusEN = g.FirstOrDefault().Requests.Status.NameEn,
                   CountOfReuqests = g.Count()
               });

            return result.ToList();
        }
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseFillVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancy(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Requests.Status.Id)
               .Select(g => new FlowsBasedStatusResponse
               {
                   StatusId = g.Key,
                   StatusAR = g.FirstOrDefault().Requests.Status.NameAr,
                   StatusEN = g.FirstOrDefault().Requests.Status.NameEn,
                   CountOfReuqests = g.Count()
               });

            return result.ToList();
        }
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseRotationProcess(Guid ProcessId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _RequestRepository.GetStatusOfRequests(ProcessId, FromDate, ToDate);

            var result = requests.GroupBy(x => x.Status.Id)
              .Select(g => new FlowsBasedStatusResponse
              {
                  StatusId = g.Key,
                  StatusAR = g.FirstOrDefault().Status.NameAr,
                  StatusEN = g.FirstOrDefault().Status.NameEn,
                  CountOfReuqests = g.Count()
              });

            return result.ToList();
        }

        #endregion

        #region Requests Based On Grade
        private async Task<List<FlowsBasedGradeResponse>> GetGradeResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcess(FromDate, ToDate);

            var result = requests.GroupBy(x => x.GradeEn)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().GradeAr,
                    GradeEN = g.FirstOrDefault().GradeEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedGradeResponse>> GetGradeResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTempAssignRepository.GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.GradeEn)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().GradeAr,
                    GradeEN = g.FirstOrDefault().GradeEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedGradeResponse>> GetGradeResponseExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransfer(FromDate, ToDate);

            var result = requests.GroupBy(x => x.GradeEn)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().GradeAr,
                    GradeEN = g.FirstOrDefault().GradeEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedGradeResponse>> GetGradeResponseRotationExtension(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtension(FromDate, ToDate);

            var result = requests.GroupBy(x => x.CurrentGradeEn)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().CurrentGradeAr,
                    GradeEN = g.FirstOrDefault().CurrentGradeEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedGradeResponse>> GetGradeResponseFillingVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancy(FromDate, ToDate);

            var result = requests.GroupBy(x => x.VacancyGrade)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().VacancyGrade,
                    GradeEN = g.FirstOrDefault().VacancyGrade,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedGradeResponse>> GetGradeResponseRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationCandidateRepository.GetRequestsOfFRotationProcessForGrade(FromDate, ToDate);
            
            var result = requests.GroupBy(x => x.Grade)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().Grade,
                    GradeEN = g.FirstOrDefault().Grade,
                });

            return result.ToList();
        }
        #endregion

        #region Requests Based On Job Title
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcess(FromDate, ToDate);

            var result = requests.GroupBy(x => x.JobTitle)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitleEn = g.FirstOrDefault().JobTitle,
                    JobTitleAr = g.FirstOrDefault().JobTitle,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTempAssignRepository.GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.JobTitle)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitleEn = g.FirstOrDefault().JobTitle,
                    JobTitleAr = g.FirstOrDefault().JobTitle,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransfer(FromDate, ToDate);

            var result = requests.GroupBy(x => x.FutureJobCode)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitleEn = g.FirstOrDefault().FutureJobTitleEn,
                    JobTitleAr = g.FirstOrDefault().FutureJobTitleAr
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseRotationExtension(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtension(FromDate, ToDate);

            var result = requests.GroupBy(x => x.CurrentJobCode)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitleEn = g.FirstOrDefault().CurrentJobNameEn,
                    JobTitleAr = g.FirstOrDefault().CurrentJobNameAr,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseFillingVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancy(FromDate, ToDate);

            var result = requests.GroupBy(x => x.VacancyJobTitleEN)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitleEn = g.FirstOrDefault().VacancyJobTitleEN,
                    JobTitleAr = g.FirstOrDefault().VacancyJobTitleAR,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await _emsRotationCandidateRepository.GetEmployeesOfFRotationProcess(FromDate, ToDate);

            var result = records.GroupBy(x => x.JobCode)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitleEn = g.FirstOrDefault().JobTitleEn,
                    JobTitleAr = g.FirstOrDefault().JobTitleAr,
                });

            return result.ToList();
        }
        #endregion

        #region Requests Based On Sector
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcess(FromDate, ToDate);

            var result = requests.GroupBy(x => x.UpComingSectorEn)
                .Select(g => new FlowsBasedSectorResponse
                {
                    CountOfReuqests = g.Count(),
                    SectorAR = g.FirstOrDefault()?.UpComingSectorAr,
                    SectorEN = g.FirstOrDefault()?.UpComingSectorEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTempAssignRepository.GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.SectorId)
                .Select(g => new FlowsBasedSectorResponse
                {
                    CountOfReuqests = g.Count(),
                    SectorAR = g.FirstOrDefault().SectorAr,
                    SectorEN = g.FirstOrDefault().SectorEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransfer(FromDate, ToDate);

            var result = requests.GroupBy(x => x.FutureSectorId)
               .Select(g => new FlowsBasedSectorResponse
               {
                   CountOfReuqests = g.Count(),
                   SectorAR = g.FirstOrDefault().FutureSectorAr,
                   SectorEN = g.FirstOrDefault().FutureSectorEn,
               });

            return result.ToList();
        }
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseRotationExtension(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtension(FromDate, ToDate);

            var result = requests.GroupBy(x => x.CurrentSectorId)
               .Select(g => new FlowsBasedSectorResponse
               {
                   CountOfReuqests = g.Count(),
                   SectorAR = g.FirstOrDefault().CurrentSectorAr,
                   SectorEN = g.FirstOrDefault().CurrentSectorEn,
               });

            return result.ToList();
        }
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseFillingVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancy(FromDate, ToDate);

            var result = requests.GroupBy(x => x.SectorEN)
               .Select(g => new FlowsBasedSectorResponse
               {
                   CountOfReuqests = g.Count(),
                   SectorAR = g.FirstOrDefault().SectorAR,
                   SectorEN = g.FirstOrDefault().SectorEN,
               });

            return result.ToList();
        }
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var records = await _emsRotationCandidateRepository.GetEmployeesOfFRotationProcess(FromDate, ToDate);

            var result = records.GroupBy(x => x.SectorId)
               .Select(g => new FlowsBasedSectorResponse
               {
                   CountOfReuqests = g.Count(),
                   SectorAR = g.FirstOrDefault()?.SectorAr == null ? g.FirstOrDefault()?.SectorEn : null,
                   SectorEN = g.FirstOrDefault()?.SectorEn,
               });

            return result.ToList();
        }
        #endregion

        #region Requests Based On Year
        private async Task<List<FlowsBasedYearResponse>> GetYearResponseTransferProcess(Guid processId, int FromDate, int ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcesByYear(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Year)
                .Select(g => new FlowsBasedYearResponse
                {
                    Year = g.Key,
                    CountOfRqs = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedYearResponse>> GetYearResponseTempAssignment(Guid processId, int FromDate, int ToDate)
        {
            var requests = await _emsTempAssignRepository.GetRequestsOfTemporaryAssignByYear(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Value.Year)
                .Select(g => new FlowsBasedYearResponse
                {
                    Year = g.Key,
                    CountOfRqs = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedYearResponse>> GetYearResponseExceptionalTransfer(int FromDate, int ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransferByYear(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Value.Year)
                .Select(g => new FlowsBasedYearResponse
                {
                    Year = g.Key,
                    CountOfRqs = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedYearResponse>> GetYearResponseRotationExtension(int FromDate, int ToDate)
        {
            var requests = await _emsRotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtensionByYear(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Value.Year)
                .Select(g => new FlowsBasedYearResponse
                {
                    Year = g.Key,
                    CountOfRqs = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedYearResponse>> GetYearResponseFillingVacancy(int FromDate, int ToDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancyByYear(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Value.Year)
                .Select(g => new FlowsBasedYearResponse
                {
                    Year = g.Key,
                    CountOfRqs = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedYearResponse>>  GetYearResponseRotationProcess(int FromDate, int ToDate)
        {
            var requests = await _emsRotationCandidateRepository.GetRequestsOfRotationProcessByYear(FromDate, ToDate);

            var result = requests.GroupBy(x => x.Year)
                .Select(g => new FlowsBasedYearResponse
                {
                    Year = g.Key,
                    CountOfRqs = g.Count()
                });

            return result.ToList();
        }
        #endregion

        #region Requests Based On Location
        private async Task<List<FlowsBasedLocationResponse>> GetLocationResponseTemporaryAss(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTempAssignRepository.GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.CurrentLocationEn)
               .Select(g => new FlowsBasedLocationResponse
               {
                   CountOfReuqests = g.Count(),
                   LocationEn = g.FirstOrDefault().CurrentLocationEn,
                   LocationAr = g.FirstOrDefault().CurrentLocationAr,
               });
            return result.ToList();
        }
        private async Task<List<FlowsBasedLocationResponse>> GetLocationResponseRotationExtension(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationExtensionRequestsDashboardRepository.GetRequestsOfRotationExtension(FromDate, ToDate);

            var result = requests.GroupBy(x => x.CurrentLocationEn)
               .Select(g => new FlowsBasedLocationResponse
               {
                   CountOfReuqests = g.Count(),
                   LocationEn = g.FirstOrDefault().CurrentLocationEn,
                   LocationAr = g.FirstOrDefault().CurrentLocationAr
               });
            return result.ToList();
        }
        #endregion

        #region Requests Based On Finanical Impact
        private async Task<List<FlowsBasedFinanicalImapctResponse>> GetFinancialImpactResponseTransferProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcessFinanicalImapct(FromDate, ToDate);

            var result = requests.GroupBy(x => x.DestinsionPortEn)
                .Select(g => new FlowsBasedFinanicalImapctResponse
                {
                    FurturePortEn = g.FirstOrDefault().DestinsionPortEn,
                    FurturePortAr = g.FirstOrDefault().DestinsionPortAr,
                    CountOfReuqestsWithFinanicalImapct = g.Where(x=>x.FinanicalImpact == true).Count(),
                    CountOfReuqestsWithoutFinanicalImapct = g.Where(x => x.FinanicalImpact != true && x.FinanicalImpact != null).Count()
                });
            return result.ToList();
        }
        private async Task<List<FlowsBasedFinanicalImapctResponse>> GetFinancialImpactResponseExceptionTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransferByFinanicalImpact(FromDate, ToDate);

            var result = requests.GroupBy(x => x.FutureLocationId)
                .Select(g => new FlowsBasedFinanicalImapctResponse
                {
                    FurturePortEn = g.FirstOrDefault().FutureLocationEn,
                    FurturePortAr = g.FirstOrDefault().FutureLocationAr,
                    CountOfReuqestsWithFinanicalImapct = g.Where(x => x.FinanicalImpact == true).Count(),
                    CountOfReuqestsWithoutFinanicalImapct = g.Where(x => x.FinanicalImpact != true && x.FinanicalImpact != null).Count()
                });
            return result.ToList();
        }
        private async Task<List<FlowsBasedFinanicalImapctResponse>> GetFinancialImpactResponseFillingVacancy(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancyByFinanicalImpact(FromDate, ToDate);

            var result = requests.GroupBy(x => x.LocationCode)
                .Select(g => new FlowsBasedFinanicalImapctResponse
                {
                    FurturePortEn = g.FirstOrDefault().LocationEN,
                    FurturePortAr = g.FirstOrDefault().LocationAR,
                    CountOfReuqestsWithFinanicalImapct = g.Where(x => x.HasFinancialImpact == true).Count(),
                    CountOfReuqestsWithoutFinanicalImapct = g.Where(x => x.HasFinancialImpact != true).Count()
                });
            return result.ToList();
        }
        private async Task<List<FlowsBasedFinanicalImapctResponse>> GetFinancialImpactResponseRotationProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsRotationCandidateDestinationRepository.GetEmployeesOfFRotationProcessFinanicalImpact(FromDate, ToDate);

            var result = requests.GroupBy(x => x.LocationId)
                .Select(g => new FlowsBasedFinanicalImapctResponse
                {
                    FurturePortEn = g.FirstOrDefault().LocationEn,
                    FurturePortAr = g.FirstOrDefault().LocationAr == null ? g.FirstOrDefault().LocationEn : null,
                    CountOfReuqestsWithFinanicalImapct = g.Where(x => x.HasFinancialImpact == true).Count(),
                    CountOfReuqestsWithoutFinanicalImapct = g.Where(x => x.HasFinancialImpact != true).Count()
                });
            return result.ToList();
        }
        #endregion

        #region Requests Based On Source Destination
        private async Task<List<FlowsBasedSourceDestinationResponse>> GetSourceDestResponseTransferProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.GetRequestsOfTransferProcess(FromDate, ToDate);

            if (requests.Count() <= 0)
                return null;

            var sourcePortRequests = requests.GroupBy(x => x.SourcePortEn)
                .Select(g => new FlowsBasedSourceDestinationResponse
                {
                    PortId = g.FirstOrDefault().SourcePortId,
                    PortAr = g.FirstOrDefault().SourcePortEn,
                    PortEn = g.FirstOrDefault().SourcePortEn,
                    CountOfSrc = g.Count()
                });

            var destinationPortRequests = requests.GroupBy(x => x.DestinsionPortEn)
                .Select(g => new FlowsBasedSourceDestinationResponse
                {
                    PortId = g.FirstOrDefault().DestinsionPortId,
                    PortAr = g.FirstOrDefault().DestinsionPortAr,
                    PortEn = g.FirstOrDefault().DestinsionPortEn,
                    CountOfDes = g.Count()
                });

            var result = sourcePortRequests.Concat(destinationPortRequests).GroupBy(x => x.PortEn)
                .Select(a => new FlowsBasedSourceDestinationResponse
                {
                    PortId = a.Key,
                    PortAr = a.FirstOrDefault().PortAr,
                    PortEn = a.FirstOrDefault().PortEn,
                    CountOfDes = a.FirstOrDefault(c => c.CountOfDes > 0)?.CountOfDes ?? 0,
                    CountOfSrc = a.FirstOrDefault(c => c.CountOfSrc > 0)?.CountOfSrc ?? 0,
                });
            return result.ToList();
        }
        private async Task<List<FlowsBasedSourceDestinationResponse>> GetSourceDestResponseExceptionalTransfer(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsExceptionalTransferRequestsDashboardsRepository.GetRequestsOfExceptionalTransfer(FromDate, ToDate);

            if (requests.Count() <= 0)
                return null;

            var sourcePortRequests = requests.GroupBy(x => x.CurrentLocationId)
               .Select(g => new FlowsBasedSourceDestinationResponse
               {
                   PortId = g.Key,
                   PortAr = g.FirstOrDefault().CurrentLocationAr,
                   PortEn = g.FirstOrDefault().CurrentLocationEn,
                   CountOfSrc = g.Count()
               });

            var destinationPortRequests = requests.GroupBy(x => x.FutureLocationId)
                .Select(g => new FlowsBasedSourceDestinationResponse
                {
                    PortId = g.Key,
                    PortAr = g.FirstOrDefault().FutureLocationAr,
                    PortEn = g.FirstOrDefault().FutureLocationEn,
                    CountOfDes = g.Count()
                });

            var result = sourcePortRequests.Concat(destinationPortRequests).GroupBy(x => x.PortId)
                .Select(a => new FlowsBasedSourceDestinationResponse
                {
                    PortId = a.Key,
                    PortAr = a.FirstOrDefault().PortAr,
                    PortEn = a.FirstOrDefault().PortEn,
                    CountOfDes = a.FirstOrDefault(c => c.CountOfDes > 0)?.CountOfDes ?? 0,
                    CountOfSrc = a.FirstOrDefault(c => c.CountOfSrc > 0)?.CountOfSrc ?? 0,
                });
            return result.ToList();
        }
        private async Task<List<FlowsBasedSourceDestinationResponse>> GetSourceDestResponseFillingVacancy(DateTime? startDate, DateTime? endDate)
        {
            var requests = await _emsMobilityFillVacancyRepository.GetRequestsOfFillVacancyBySourceDestination(startDate, endDate);

            if (requests.Count() <= 0)
                return null;

            var sourcePortRequests = requests.GroupBy(x => x.EmployeeLocationCode)
               .Select(g => new FlowsBasedSourceDestinationResponse
               {
                   PortId = g.Key,
                   PortAr = g.FirstOrDefault().EmployeeLocationEN,
                   PortEn = g.FirstOrDefault().EmployeeLocationEN,
                   CountOfSrc = g.Count()
               });

            var destinationPortRequests = requests.GroupBy(x => x.LocationCode)
                .Select(g => new FlowsBasedSourceDestinationResponse
                {
                    PortId = g.Key,
                    PortAr = g.FirstOrDefault().LocationEN,
                    PortEn = g.FirstOrDefault().LocationEN,
                    CountOfDes = g.Count()
                });

            var result = sourcePortRequests.Concat(destinationPortRequests).GroupBy(x => x.PortId)
                .Select(a => new FlowsBasedSourceDestinationResponse
                {
                    PortId = a.Key,
                    PortAr = a.FirstOrDefault().PortEn,
                    PortEn = a.FirstOrDefault().PortEn,
                    CountOfDes = a.FirstOrDefault(c => c.CountOfDes > 0)?.CountOfDes ?? 0,
                    CountOfSrc = a.FirstOrDefault(c => c.CountOfSrc > 0)?.CountOfSrc ?? 0,
                });
            return result.ToList();
        }   
        private async Task<List<FlowsBasedSourceDestinationResponse>> GetSourceDestResponseRotationProcess(DateTime? startDate, DateTime? endDate)
        {
            var recordsOfOriginal = await _emsRotationCandidateRepository.GetEmployeesOfFRotationProcess(startDate, endDate);
            
            var sourcePortEmployees = recordsOfOriginal.GroupBy(x => x.LocationId)
              .Select(g => new FlowsBasedSourceDestinationResponse
              {
                  PortId = g.Key,
                  PortAr = g.FirstOrDefault()?.LocationAr == null ? g.FirstOrDefault()?.LocationEn : null,
                  PortEn = g.FirstOrDefault()?.LocationEn,
                  CountOfSrc = g.Count()
              });

            var recordsOfDestination = await _emsRotationCandidateDestinationRepository.GetEmployeesOfFRotationProcess(startDate, endDate);

            var DestinationPortEmployees = recordsOfDestination.GroupBy(x => x.LocationId)
             .Select(g => new FlowsBasedSourceDestinationResponse
             {
                 PortId = g.Key,
                 PortAr = g.FirstOrDefault()?.LocationAr == null ? g.FirstOrDefault().LocationEn : null,
                 PortEn = g.FirstOrDefault()?.LocationEn,
                 CountOfSrc = g.Count()
             });
            
            var result = sourcePortEmployees.Concat(DestinationPortEmployees).GroupBy(x => x.PortId)
                .Select(a => new FlowsBasedSourceDestinationResponse
                {
                    PortId = a.Key,
                    PortAr = a.FirstOrDefault().PortEn,
                    PortEn = a.FirstOrDefault().PortEn,
                    CountOfDes = a.FirstOrDefault(c => c.CountOfDes > 0)?.CountOfDes ?? 0,
                    CountOfSrc = a.FirstOrDefault(c => c.CountOfSrc > 0)?.CountOfSrc ?? 0,
                });

            return result.ToList();
        }
        #endregion
    }
}
