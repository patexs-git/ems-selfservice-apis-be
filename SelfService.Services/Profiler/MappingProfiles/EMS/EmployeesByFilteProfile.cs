using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MaptEmployeeByFilter()
        {
            CreateMap<EmployeeEmployeesByFilte, GetEmployeeByFilterResponseDto>()
                .ReverseMap();

        }
    }
}
