using SelfService.Entities.Entities;
using SelfService.Services.Services.SelfServicesService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SystemConfigurationsService
{
    public interface ISystemConfigurationsService
    {
        Task<ServiceOutput> GetSystemConfigurationByKey(string configurationKey);

    }
}
