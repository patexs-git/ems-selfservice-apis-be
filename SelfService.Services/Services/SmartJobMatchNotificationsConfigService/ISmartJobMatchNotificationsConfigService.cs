using SelfService.Entities.Entities;
using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using SelfService.Services.Services.SmartJobMatchNotificationsConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SmartJobMatchNotificationsConfigService
{
    public interface ISmartJobMatchNotificationsConfigService : ICrudService<SmartJobMatchingNotificationsConfigurations, EditSmartJobMatchNotificationsConfigDto, SmartJobMatchNotificationsConfigDto>
    {
        Task<ServiceOutput> EditSmartJobMatchNotificationsConfig(EditSmartJobMatchNotificationsConfigDto model);
        Task<ServiceOutput> GetAllSmartJobMatchNotificationsConfig();
    }
}
