using SelfService.Entities.Entities;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.BaseServices;
using SelfService.Services.Services.HandoverChecklistConfigurationService.Dto;

namespace SelfService.Services.Services.HandoverChecklistConfigurationService
{
    public interface IHandoverChecklistConfigurationService : ICrudService<HandoverChecklistConfiguration, AddHandoverChecklistConfigurationDto, HandoverChecklistConfigurationDto>
    {
        Task<ServiceOutput> AddHandoverAsync(AddHandoverChecklistConfigurationDto model);
        Task<ServiceOutput> UpdateHandoverAsync(AddHandoverChecklistConfigurationDto model);
        Task<ServiceOutput> DeleteHandoverAsync(Guid id);
        Task<ServiceOutput> GetAllHandoverItems(HandoverChecklistFilterRequestModel model);

    }
}
