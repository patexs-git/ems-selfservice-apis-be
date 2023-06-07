using Youxel.Dtos.StcAccessReport;
using System.Collections.Generic;

namespace SelfService.Domain.Abstraction
{
    public interface IStcAccessReportRepository
    {
        List<StcItAccessServiceReportDTO> GetStcItAccessServicesReport(ReportFilterDTO filter);
    }
}
