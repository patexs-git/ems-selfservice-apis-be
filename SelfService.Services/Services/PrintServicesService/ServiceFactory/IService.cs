using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.PrintServicesService.ServiceFactory
{
    public interface IService
    {
        Task<AttachmentResponseDto> ExportServiceRequestDetailsAsPdf(object serviceRequestPayload);
        Task<AttachmentResponseDto> ExportjobinterviewServiceRequestDetailsAsPdf(object serviceRequestPayload);
        Task<AttachmentResponseDto> ExportCertificateOfEmployeeAsPdf(object serviceRequestPayload);
        Task<AttachmentResponseDto> ExportCertificateOfKafaatTrianeeAsPdf(object serviceRequestPayload);
        
    }
}
