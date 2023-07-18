using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSGeneralConfigService.DTO;
using SelfService.Services.Services.GeneralConfigService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.GeneralConfigService
{
    public interface IEMSGeneralConfigService : ICrudService<EMSGeneralConfiguration, EMSGeneralConfigRequest, EMSGeneralConfigResponse>
    {
        Task<ServiceOutput> SaveEMSGeneralConfiguration(EMSGeneralConfigRequest dto);
        Task<ServiceOutput> GetEMSGeneralConfiguration();
    }
}
