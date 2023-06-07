using SelfService.Entities.Entities;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapInterviewEvaluationTemplateConfig()
        {
            CreateMap<InterviewEvaluationTemplateConfigurations, InterviewEvaluationTemplateDto>()
                .ReverseMap();
            CreateMap<InterviewEvaluationTemplateConfigurations, EditInterviewEvaluationTemplateDto>()
                .ReverseMap();
        }
    }


}
