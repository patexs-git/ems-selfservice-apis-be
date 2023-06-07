using SelfService.Entities.Entities;
using SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice.Dto;
using SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void InterviewAssessmentWeightageConfigurationProfile()
        {
            CreateMap<InterviewAssessmentWeightageConfigurations, InterviewAssessmentWeightageConfigurationDto>()
                .ReverseMap();
            CreateMap<InterviewAssessmentWeightageConfigurations, EditInterviewAssessmentWeightageConfigurationDto>()
                .ReverseMap();
        }
    }
    
}
