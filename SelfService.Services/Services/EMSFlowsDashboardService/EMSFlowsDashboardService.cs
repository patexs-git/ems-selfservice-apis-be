using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.EMSReport;
using SelfService.Services.Services.EMSFlowsDashboardService.DTO;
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
        public EMSFlowsDashboardService(IEMSTransferProcessDashboardRepositoy emsTransferProcessDashboardRepositoy,
           IEMSTempAssignmentRequestsDashboardsRepository emsTempAssignRepository)
        {
            _emsTransferProcessDashboardRepositoy = emsTransferProcessDashboardRepositoy;
            _emsTempAssignRepository = emsTempAssignRepository;
        }

        #region Main Method
        public async Task<ServiceOutput> GetRequestsBasedStatus(FlowsDashboardRequest request)
        {
            List<FlowsBasedStatusResponse> result = new List<FlowsBasedStatusResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetStatusResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);
                    
                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetStatusResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);
            }
            return null;
        }
        public async Task<ServiceOutput> GetRequestsBasedGrade(FlowsDashboardRequest request)
         {
            List<FlowsBasedGradeResponse> result = new List<FlowsBasedGradeResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetGradeResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);
                    
                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetGradeResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);
            }
            return null;
         }
        public async Task<ServiceOutput> GetRequestsBasedJobTitle(FlowsDashboardRequest request)
        {
            List<FlowsBasedJobTitleResponse> result = new List<FlowsBasedJobTitleResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetJobTitleResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetJobTitleResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);
            }
            return null;
        }
        public async Task<ServiceOutput> GetRequestsBasedSector(FlowsDashboardRequest request)
        {
            List<FlowsBasedSectorResponse> result = new List<FlowsBasedSectorResponse>();

            switch (request.ProcessType)
            {
                case var processId when (processId == ServicesTypes.TransferProcess):

                    result = await GetSectorResponseTransferProcess(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);

                case var processId when (processId == ServicesTypes.TemporaryAssignment):

                    result = await GetSectorResponseTempAssignment(processId, request.FromDate, request.ToDate);
                    return GetResponse(result);
            }
            return null;
        }
        #endregion

        #region Requests Based On Status
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await GetRequestsOfTransferProcess(FromDate, ToDate);

            var result = requests.GroupBy(x => x.StatusId)
                .Select(g => new FlowsBasedStatusResponse
                {
                    StatusId = g.Key,
                    StatusAR = g.FirstOrDefault().Status.NameAr,
                    StatusEN = g.FirstOrDefault().Status.NameEn,
                    CountOfReuqests = g.Count()
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedStatusResponse>> GetStatusResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.statusId)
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
            var requests = await GetRequestsOfTransferProcess(FromDate, ToDate);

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
            var requests = await GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.GradeEn)
                .Select(g => new FlowsBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().GradeAr,
                    GradeEN = g.FirstOrDefault().GradeEn,
                });

            return result.ToList();
        }
        #endregion

        #region Requests Base On Job Title
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await GetRequestsOfTransferProcess(FromDate, ToDate);

            var result = requests.GroupBy(x => x.JobTitle)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitle = g.FirstOrDefault().JobTitle,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedJobTitleResponse>> GetJobTitleResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.JobTitle)
                .Select(g => new FlowsBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitle = g.FirstOrDefault().JobTitle,
                });

            return result.ToList();
        }
        #endregion

        #region Requests Based On Sector
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseTransferProcess(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await GetRequestsOfTransferProcess(FromDate, ToDate);

            var result = requests.GroupBy(x => x.SectorId)
                .Select(g => new FlowsBasedSectorResponse
                {
                    CountOfReuqests = g.Count(),
                    SectorAR = g.FirstOrDefault().SectorAr,
                    SectorEN = g.FirstOrDefault().SectorEn,
                });

            return result.ToList();
        }
        private async Task<List<FlowsBasedSectorResponse>> GetSectorResponseTempAssignment(Guid processId, DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await GetRequestsOfTemporaryAssign(FromDate, ToDate);

            var result = requests.GroupBy(x => x.SectorId)
                .Select(g => new FlowsBasedSectorResponse
                {
                    CountOfReuqests = g.Count(),
                    SectorAR = g.FirstOrDefault().SectorAr,
                    SectorEN = g.FirstOrDefault().SectorEn,
                });

            return result.ToList();
        }
        #endregion

        #region Two methods for Common Query
        private async Task<IEnumerable<EMSTransferProcesRequestsDashboard>> GetRequestsOfTransferProcess(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x =>
              (FromDate == null || x.CreatedDate >= FromDate)
              && (ToDate == null || x.CreatedDate <= ToDate),
              include: src => src.Include(x => x.Status));

            return requests;
        }
        private async Task<IEnumerable<EMSTempAssignmentRequestsDashboard>> GetRequestsOfTemporaryAssign(DateTime? FromDate, DateTime? ToDate)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
              (FromDate == null || x.CreatedDate >= FromDate)
              && (ToDate == null || x.CreatedDate <= ToDate));

            return requests;
        }
        #endregion
    }
}
