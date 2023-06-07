using SelfService.Entities.Entities;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using SelfService.Services.Services.TasksService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.ScoringEngineConfig
{
    public interface IScoringEngineConfigService : ICrudService<ScoringEngineConfigurations,AddScoringEngineConfigDto, ScoringEngineConfigDto>
    {
         Task<ServiceOutput> EditScoringEngineConfig(AddScoringEngineConfigDto model);
         Task<ServiceOutput> GetAllScoringEngineConfig();
        Task<ScoringEngineConfigrationApplicationRequestDto> GetScoringEngineConfig();
    }
}
