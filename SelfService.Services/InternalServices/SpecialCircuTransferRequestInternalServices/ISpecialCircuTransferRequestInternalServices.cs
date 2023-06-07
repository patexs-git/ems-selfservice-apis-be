using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System.Threading.Tasks;

namespace SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices
{
    public interface ISpecialCircuTransferRequestInternalServices
    {
        Task<TransferSpecialCircuLevelConfigCommonModel> GetByCriteria(MachMapReqDto machMapReqDto);
        Task<string> GetNextApproval(Request request, Action action, bool isInitiateRequest, string nextApprovalfromPayload = null);
    }
}
