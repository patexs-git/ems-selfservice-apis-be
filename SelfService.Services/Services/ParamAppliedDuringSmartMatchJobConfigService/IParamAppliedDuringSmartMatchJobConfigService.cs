using SelfService.Entities.Entities;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService
{
    public interface IParamAppliedDuringSmartMatchJobConfigService : ICrudService<ParamAppliedDuringSmartMatchJobConfigurations, EditParamAppliedDuringSmartMatchJobConfigDto, ParamAppliedDuringSmartMatchJobConfigDto>
    {
        Task<ServiceOutput> EditParamAppliedDuringSmartMatchJobConfig(EditParamAppliedDuringSmartMatchJobConfigDto model);
        Task<ServiceOutput> GetAllParamAppliedDuringSmartMatchJobConfig();
    }
}
