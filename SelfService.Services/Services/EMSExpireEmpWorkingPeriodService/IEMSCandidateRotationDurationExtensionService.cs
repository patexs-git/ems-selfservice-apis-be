using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService
{
    public interface IEMSCandidateRotationDurationExtensionService
    {
        Task<ServiceOutput> RotationTenureEndingNotificationList();
        Task<ServiceOutput> RotationTenureEndingGridView(EMSCandidateRotationDurationExtensionGridRequest dto);
        Task<ServiceOutput> UpdateTenureRotationExtensionStauts(EMSExtendRotationRequest model);
        Task<ServiceOutput> IsRotationExtensionRequestValid(RotationExtensionRequestValidationDto dto, string userEmail, Language languageCode);
    }
}
