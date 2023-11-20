using SelfService.Domain.DTO.RotationRequest;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.EMSRotationRequestService
{
    public interface IEMSRotationRequestService
    {
        Task<ServiceOutput> GetRotationRequestDetails(Guid requestId);
        Task<ServiceOutput> GetAllRotationRequestCandidates(RotationCandidateFilterDto filter);
        Task<ServiceOutput> GetHRFutureInfo(Guid rotationCandidateId);
        Task<ServiceOutput> EditHRFutureInfo(EditHRFutureInfoDto dto);
        Task<ServiceOutput> UpdateCompensationDirectorSendBack(UpdateCompensationDirectorSendBackDto dto);
        Task<ServiceOutput> GetRotationCandidateDetatils(Guid rotationCandidateId);
        Task<ServiceOutput> GetRotationCandidateCompensation(Guid rotationCandidateId);
        Task<ServiceOutput> UpdateRotationCandidateCompensation(UpdateRotationCandidateCompensationDto dto);
        Task<ServiceOutput> GetRotationCandidateForHandover(string requestOrder, string userEmail, Language languageCode);
        Task<ServiceOutput> GetRotationCandidatesForBPM(string requestOrder);
    }
}
