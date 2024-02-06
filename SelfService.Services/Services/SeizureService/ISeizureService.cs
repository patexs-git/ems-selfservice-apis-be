using SelfService.Entities.Entities;
using SelfService.Services.Services.DependentService.Dto;
using SelfService.Services.Services.SeizureService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SeizureService
{
    public interface ISeizureService
    {
        Task<ServiceOutput> GetAllSeizureReportsByMonth();
        Task<ServiceOutput> GetMonthlySeizureApprovedDDL();
        Task<ServiceOutput> CheckEmployeeRole(string userName);
        Task<ServiceOutput> UpdateReward(decimal reward, Guid seizureId, string notes);
        Task<ServiceOutput> GetPagedAsync(BaseParam<SiezureFilterDto> filter);
        Task<ServiceOutput> CheckForSeizureSpecialNumber(string seizureNumber, string violationType);
        Task<bool> CheckForSeizureNotRepeatedReport(string seizureSpecialNumber);
        SeizureRequest CalculatSeizureReward(SeizureRequest seizureRequest);
        string SeizureMainViolationPrefix(string seizureMainViolation);
        SeizureRequest CalculatSeizureOfficersReward(SeizureRequest seizureRequest, decimal reward);
        Task<ServiceOutput> GetApprovedRequestsAsync(int year, int month);
        Task<ServiceOutput> ExecuteSeizureAction(Actions action, Guid seizureId,string userName);
    }
}
