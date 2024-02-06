using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.FormRepository;
using SelfService.Services.Services.SelfServicesService.Validators;
using SelfService.Services.Services.SystemConfigurationsService.Dto;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.SystemConfigurationsService
{
    public class SystemConfigurationsService : ServiceResponse, ISystemConfigurationsService
    {
        private readonly ISystemConfigurationsRepository _systemConfigurationsRepository;

        public SystemConfigurationsService(ISystemConfigurationsRepository systemConfigurationsRepository)
        {
            _systemConfigurationsRepository = systemConfigurationsRepository;
        }

        public async Task<ServiceOutput> GetSystemConfigurationByKey(string configurationKey)
        {
            var respone = await _systemConfigurationsRepository.GetSystemConfigurationByKey(configurationKey);
            if (respone == null)
                return GetResponse("No Data Found");
            return GetResponse(new SystemConfigurationDto { ValueEn = respone.ValueEn, ValueAr = respone.ValueAr });
        }
    }
}
