using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig  
    {
        public void MapEMSRotationExtensionReportsProfile()
        {
            CreateMap<EMSRotationExtensionRequestsDashboard, EMSReportRotationExtensionResponse>().ReverseMap();
            CreateMap<EMSRotationExtensionRequestsDashboard,EMSReportRotationExtentionDashDto>().ReverseMap();
        }
    }
}
