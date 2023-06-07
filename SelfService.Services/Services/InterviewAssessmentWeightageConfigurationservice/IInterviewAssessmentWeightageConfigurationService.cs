using SelfService.Entities.Entities;
using SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice
{
    public interface IInterviewAssessmentWeightageConfigurationService : ICrudService<InterviewAssessmentWeightageConfigurations, EditInterviewAssessmentWeightageConfigurationDto, InterviewAssessmentWeightageConfigurationDto>
    {
        Task<ServiceOutput> EditInterviewAssessmentWeightageConfig(EditInterviewAssessmentWeightageConfigurationDto model);
        Task<ServiceOutput> GetAllInterviewAssessmentWeightageConfig();
    }
}
