using SelfService.Entities.Entities;
using SelfService.Services.Services.SavingDeductionService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Profiler.MappingProfiles
{
    public partial class AutoMapperConfig
    {
        public void MapSavingDeductionAction()
        {
            CreateMap<SavingDeductionAction, SavingDeduction>();
            CreateMap<SavingDeduction, SavingDeductionAction>()
                .ForMember(x => x.Id, opt => opt.Ignore());

        }
    }
}
