using Microsoft.AspNetCore.Http;
using SelfService.Entities.Entities;
using SelfService.Services.Services.MobilityEngineConfigurationService.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.MobilityEngineConfigurationService
{
    public interface IMobilityEngineConfigurationService : ICrudService<EMSMobilityEngineConfiguration, MobilityEngineConfigRequest, MobilityEngineConfigResponse>
    {
        Task<ServiceOutput> SaveConfigrations(MobilityEngineConfigRequest model);
        Task<ServiceOutput> GetConfigrations();
        Task<ServiceOutput> SaveMobilityEngineConfigurationSheet(IFormFile File);
        Task<ServiceOutput> GetMobilityEngineViolations();
    }
}
