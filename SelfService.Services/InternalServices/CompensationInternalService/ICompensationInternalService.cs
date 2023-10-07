using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.CompensationInternalService
{
    public interface ICompensationInternalService
    {
        Task<GetEmployeeCompensationDto> GetAutoFutureEmployeeCompensation(string employeeId, string futurePositionCode);
    }
}
