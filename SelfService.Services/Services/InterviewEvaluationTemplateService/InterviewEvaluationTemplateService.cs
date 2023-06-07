using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.InterviewEvaluationTemplateService.Dto;
using SelfService.Services.Services.ScoringEngineConfig;
using System;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InterviewEvaluationTemplateService
{
    public class InterviewEvaluationTemplateService : CrudService<InterviewEvaluationTemplateConfigurations, EditInterviewEvaluationTemplateDto, InterviewEvaluationTemplateDto>, IInterviewEvaluationTemplateService
    {
        #region fields

        private readonly ILogger<ScoringEngineConfigService> _logger;

        #endregion fields
        public InterviewEvaluationTemplateService(IServiceBaseParameter<InterviewEvaluationTemplateConfigurations, Guid?> parameters,
        ILogger<ScoringEngineConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }

        public async Task<ServiceOutput> EditInterviewEvaluationTemplateConfig(EditInterviewEvaluationTemplateDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditInterviewEvaluationTemplateDto
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,InterviewTempDetails = oldEntity.InterviewTempDetails,
                    IsDeleted = true
                };
                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_15");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }

        }


        public async Task<ServiceOutput> GetAllInterviewEvaluationTemplateConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<InterviewEvaluationTemplateConfigurations, InterviewEvaluationTemplateDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
}
