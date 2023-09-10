using SelfService.Domain.DTO.EmsReport;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSReport
{
    public interface IEMSReportService
    {
        ServiceOutput GetRequestsForLogReportInternalJobPosting(InternalJobPostingDto dto);

        // --------------------------------------- Phase 3 -------------------------------------------

        Task<ServiceOutput> GetRequestsForLogReportTransferProcess(EMSReportTransferProcessRequest dto);
        Task<ServiceOutput> GetRequestsForLogReportTempAssign(EMSReportTempAssignRequest dto);
        Task<ServiceOutput> AddTempAssignRequestAsync(SelfService.Domain.DTO.EmsReport.EMSTempAssignReportDto model);
        Task<ServiceOutput> GetRequestsForLogReportExceptionalTransfer(EMSReportExceptionalTransferRequest dto);
        Task<ServiceOutput> GetRequestsForLogReportRotationExtension(EMSReportRotationExtensionRequest dto);
        Task<ServiceOutput> AddRotationExtentionAsync(SelfService.Domain.DTO.EmsReport.EMSReportRotationExtentionDashDto model);
        Task<ServiceOutput> GetRequestsForLogReportFillVacancy(EMSReportFillVacancyRequest dto);
        Task<ServiceOutput> GetRequestsForLogReportRotation(EMSReportRotationRequest dto);
        Task<ServiceOutput> GetRequestsForGridLogReportRotation(EMSReportGridRotationRequest dto);
    }
}
