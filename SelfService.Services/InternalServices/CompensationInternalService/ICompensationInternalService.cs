using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.CompensationInternalService
{
    public interface ICompensationInternalService
    {
        Task<AutoFutureEmployeeCompensationDto> GetAutoFutureEmployeeCompensation(string employeeId, string futurePositionCode);
    }
}
