using SelfService.Entities.Entities;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SpecialCaseScoringConfigurationService
{
    public interface ISpecialCaseScoringConfigurationService: ICrudService<SpecialCaseScoringConfiguration, AddSpecialCaseScoringConfigurationDto, SpecialCaseScoringConfigurationDto>
    {
        Task<ServiceOutput> AddSpecialCaseScoring(AddSpecialCaseScoringConfigurationDto model);
        Task<ServiceOutput> DeleteSpecialCaseScoring(Guid id);
        Task<ServiceOutput> GetAllSpecialCaseScoringConfigurationRequest(SpecialCircuTrasnferReqFilter filter);
        //Task<ServiceOutput> UpdateSpecialCaseScoring(UpdateSpecialCaseScoringConfigurationDto model);
        Task<ServiceOutput> UpdateSpecialCaseScoring(AddSpecialCaseScoringConfigurationDto model);

    }
}
