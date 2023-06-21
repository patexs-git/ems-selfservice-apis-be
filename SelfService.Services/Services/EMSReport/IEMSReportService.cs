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
        ServiceOutput GetRequestsForLogReport_InternalJobPosting(InternalJobPostingDto dto);
    }
}
