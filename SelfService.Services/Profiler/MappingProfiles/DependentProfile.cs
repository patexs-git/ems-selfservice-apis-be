using SelfService.Entities.Entities;
using SelfService.Services.Services.AdminDashboard.Dto;
using SelfService.Services.Services.DependentService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapDependentProfile()
        {
            CreateMap<Dependent, DependentDto>().ReverseMap();
        }
    }
}
