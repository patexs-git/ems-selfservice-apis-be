using SelfService.Domain.DTO.EmsReport;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapEMSTempAssignmentProfiler()
        {
            CreateMap<EMSTempAssignmentRequestsDashboard, EMSReportTempAssignResponse>().ReverseMap();
            CreateMap<EMSTempAssignReportDto, EMSTempAssignmentRequestsDashboard>().ReverseMap();
        }
    }
}
