using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using System;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.EMSRotationRequestInternalService
{
    public interface IEMSRotationRequestInternalService
    {
        Task<bool> AddRotationRequest(Guid requestId);
        Task<GetRotationRequestFocalPointsDto> GetRotationRequestFocalPoints(string requestOrder);
    }
}
