using SelfService.Entities.Entities;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.OnboardingChecklistConfigurationService
{
    public interface IOnboardingChecklistConfigurationService : ICrudService<OnboardingChecklistConfiguration, AddOnboardingChecklistConfigurationDto, OnboardingChecklistConfigurationDto>
    {
        Task<ServiceOutput> AddOnboardingConfig(AddOnboardingChecklistConfigurationDto model);
        Task<ServiceOutput> UpdateOnboardingConfig(AddOnboardingChecklistConfigurationDto model);
        Task<ServiceOutput> DeleteOnboardingConfig(Guid id);
        Task<ServiceOutput> GetAllOnboardingConfig(OnboardingFilterRequestModel model);
    }
  
}
