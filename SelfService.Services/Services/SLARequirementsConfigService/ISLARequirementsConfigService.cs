using SelfService.Entities.Entities;
 using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SLARequirementsConfigService
{
    public interface ISLARequirementsConfigService : ICrudService<SLARequirementsConfigurations, EditSLARequirementsConfigDto, SLARequirementsConfigDto>
    {
        Task<ServiceOutput> EditSLARequirementsConfig(EditSLARequirementsConfigDto model);
        Task<ServiceOutput> GetAllSLARequirementsConfig();
    }
}
