using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeEvaluationService.Dto;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;

namespace SelfService.Services.Profiler.MappingProfiles
{
  
    public partial class AutoMapperConfig
    {
        public void MapEmployeeEvaluation()
        {
            CreateMap<EmployeeEvaluation, EmployeeEvaluationDto>()
                .ReverseMap();
            CreateMap<EmployeeEvaluation, AddEmployeeEvaluationDto>()
                .ReverseMap();
        }
    }
}
