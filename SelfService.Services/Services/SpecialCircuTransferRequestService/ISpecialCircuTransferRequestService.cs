using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService
{
   public interface ISpecialCircuTransferRequestService : ICrudService<SpecialCircuTransferRequest, AddSpecialCircuTransferRequestDto, SpecialCircuTransferRequestDto>
    {
        Task<ServiceOutput> creatSpecialCircuTransferRequest(AddSpecialCircuTransferRequestDto specialCircuTransferRequest);
        Task<ServiceOutput> UpdateSpecialCircuTransferRequest(AddSpecialCircuTransferRequestDto specialCircuTransferRequest);
        Task<ServiceOutput> DeleteSpecialCircuTransferRequest(Guid SpId);
        Task<ServiceOutput> GetSpecialCircuTransferRequest(SpecialCircuTrasnferReqFilter filter);
        Task<ServiceOutput> GetSpecialCircuTransferRequestById(Guid specialCircuTransfeId);
        Task<ServiceOutput> MachMapReq(MachMapReqDto machMaPReq);
    }
}
