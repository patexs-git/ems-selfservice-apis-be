using SelfService.Domain.DTO.CompensationConfigDto;
using SelfService.Domain.DTO.EmployeeProfile;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeProfileService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapCompensationConfigurations()
        {
            CreateMap<CompensationConfigurations, CompensationConfigDto>()
               .ReverseMap();
        }
    }
}
