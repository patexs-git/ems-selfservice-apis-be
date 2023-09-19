using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSRotationRequestService
{
    public interface IEMSRotationRequestService
    {
        Task<ServiceOutput> GetRotationRequestDetails(Guid requestId);

    }
}
