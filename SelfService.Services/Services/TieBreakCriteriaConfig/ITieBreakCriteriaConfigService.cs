using SelfService.Entities.Entities;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using SelfService.Services.Services.TieBreakCriteriaConfig.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.TieBreakCriteriaConfig
{
    public interface ITieBreakCriteriaConfigService : ICrudService<TieBreakCriteriaConfigurations, EditTieBreakCriteriaConfigDto, TieBreakCriteriaConfigDto>
    {
        Task<ServiceOutput> EditTieBreakCriteriaConfig(EditTieBreakCriteriaConfigDto model);
        Task<ServiceOutput> GetAllTieBreakCriteriaConfig();
        Task<TieBreakScoringConfigrationApplicationRequestDto> GetScoringEngineConfig();
    }
}
