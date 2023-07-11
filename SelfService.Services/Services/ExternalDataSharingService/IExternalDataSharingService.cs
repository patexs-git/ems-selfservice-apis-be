using SelfService.Domain.DTO;
using SelfService.Services.Services.ExternalDataSharingService.Dto;
using System.Threading.Tasks;
using Youxel.Dtos;

namespace SelfService.Services.Services.ExternalDataSharingService
{
    public interface IExternalDataSharingService
    {
        ExternaldataSharingFormDto PrepareExternalDataSharingDto(InitiateRequestDto[] payload);
        Task<bool> IsValidLookupsAsync(ExternaldataSharingFormDto externaldataSharingFormDto,Language language);
    }
}
