using SelfService.Services.Services.EMSRotationPlanPreparationService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSRotationPlanPreparation
{
    public interface IEMSRotationPlanPreparationService
    {
        Task<ServiceOutput> AddAsync(AddPlanPreparationDto dto);
        Task<ServiceOutput> GetAsync(GetGridPlanPreparation filter);
        Task<ServiceOutput> UpdateRotationPlanFileId(UpdateRotationPlanFileIdDto dto);
    }
}
