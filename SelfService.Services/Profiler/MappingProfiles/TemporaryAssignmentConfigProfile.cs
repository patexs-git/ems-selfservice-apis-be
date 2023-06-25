using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapTemporaryAssignmentConfiguration()
        {
            CreateMap<TemporaryAssignmentConfiguration, TemporaryAssignmentDTO>()
                .ReverseMap();
        }
    }
}
