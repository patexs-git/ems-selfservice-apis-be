using SelfService.Entities.Entities;
using SelfService.Services.Services.GeneralSettingsConfigService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.GeneralSettingsConfigService
{
    public interface IGeneralSettingsConfigService : ICrudService<GeneralSettingsConfigurations, EditGeneralSettingsConfigDto, GeneralSettingsConfigDto>
    {
        Task<ServiceOutput> EditGeneralSettingsConfig(EditGeneralSettingsConfigDto model);
        Task<ServiceOutput> GetAllGeneralSettingsConfig();
    }
}
