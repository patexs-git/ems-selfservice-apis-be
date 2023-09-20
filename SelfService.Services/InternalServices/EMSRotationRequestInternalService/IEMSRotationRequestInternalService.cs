using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using System;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.EMSRotationRequestInternalService
{
    public interface IEMSRotationRequestInternalService
    {
        Task<bool> AddRotationRequest(Request request);
        Task<GetRotationRequestFocalPointsDto> GetRotationRequestFocalPoints(string requestOrder);
    }
}
