using SelfService.Entities.Entities;
using SelfService.Services.Services.HandoverChecklistConfigurationService.Dto;
using SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.ITReceiveRequestConfigurationService
{
    public interface IITReceiveRequestConfigurationService : ICrudService<ITReceiveRequestConfiguration, AddITReceiveChecklistConfigurationDto, ITReceiveChecklistConfigurationDto>
    {
        Task<ServiceOutput> UpdateITReceiveRequestConfiguration(AddITReceiveChecklistConfigurationDto model);
        Task<ServiceOutput> AddITReceiveRequestConfiguration(AddITReceiveChecklistConfigurationDto model);
        Task<ServiceOutput> DeleteITReceiveRequestConfiguration(Guid id);
        Task<ServiceOutput> GetAllITReceiveRequestItems(ITReceiveChecklistFilterRequestModel model);

    }
}
