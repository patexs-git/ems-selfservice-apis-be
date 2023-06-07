using SelfService.Entities.Entities;
 using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices;
using SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService
{
    public class ParamAppliedDuringSmartMatchJobConfigService : CrudService<ParamAppliedDuringSmartMatchJobConfigurations, EditParamAppliedDuringSmartMatchJobConfigDto, ParamAppliedDuringSmartMatchJobConfigDto>, IParamAppliedDuringSmartMatchJobConfigService
    {
        #region fields

        private readonly ILogger<ParamAppliedDuringSmartMatchJobConfigService> _logger;

        #endregion fields
        public ParamAppliedDuringSmartMatchJobConfigService(IServiceBaseParameter<ParamAppliedDuringSmartMatchJobConfigurations, Guid?> parameters,
        ILogger<ParamAppliedDuringSmartMatchJobConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }
        public async Task<ServiceOutput> EditParamAppliedDuringSmartMatchJobConfig(EditParamAppliedDuringSmartMatchJobConfigDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditParamAppliedDuringSmartMatchJobConfigDto { Id = oldEntity.Id, 
                    ModifiedDate = DateTime.Now, NumOfCompetencyForMatching=oldEntity.NumOfCompetencyForMatching
                    ,CompetencyMatchPercentage = oldEntity.CompetencyMatchPercentage,JobFamily=oldEntity.JobFamily,
                    Education=oldEntity.Education,YearsOfExperience=oldEntity.YearsOfExperience,
                    Competency=oldEntity.Competency, IsDeleted = true };
                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_15");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }

        }


        public async Task<ServiceOutput> GetAllParamAppliedDuringSmartMatchJobConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<ParamAppliedDuringSmartMatchJobConfigurations, ParamAppliedDuringSmartMatchJobConfigDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
}
