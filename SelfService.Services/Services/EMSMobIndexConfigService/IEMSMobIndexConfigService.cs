using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSMobIndexConfigService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSMobIndexConfigService
{
    public interface IEMSMobIndexConfigService : ICrudService<EMSMobilityIndexConfiguration, EMSMobIndexConfigRequest, EMSMobIndexConfigResponse>
    {
        Task<ServiceOutput> EditMobIndexConfig(EMSMobIndexConfigRequest model);
        Task<ServiceOutput> GetAllMobIndexConfig();
        Task<EMSMobilityIndexConfiguApplicationRequestDTO> GetMobIndexConfig();
    }
}
