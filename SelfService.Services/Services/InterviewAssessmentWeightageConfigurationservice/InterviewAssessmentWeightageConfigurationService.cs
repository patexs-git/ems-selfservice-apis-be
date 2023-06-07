using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
  using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice.Dto;

namespace SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice
{
    public class InterviewAssessmentWeightageConfigurationService : CrudService<InterviewAssessmentWeightageConfigurations, EditInterviewAssessmentWeightageConfigurationDto, InterviewAssessmentWeightageConfigurationDto>, IInterviewAssessmentWeightageConfigurationService
    {
        #region fields

        private readonly ILogger<InterviewAssessmentWeightageConfigurationService> _logger;

        #endregion fields
        public InterviewAssessmentWeightageConfigurationService(IServiceBaseParameter<InterviewAssessmentWeightageConfigurations, Guid?> parameters,
        ILogger<InterviewAssessmentWeightageConfigurationService> logger) : base(parameters)
        {
            _logger = logger;
        }

        public async Task<ServiceOutput> EditInterviewAssessmentWeightageConfig(EditInterviewAssessmentWeightageConfigurationDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditInterviewAssessmentWeightageConfigurationDto { Id = oldEntity.Id, ModifiedDate = DateTime.Now, 
                    PersonalInterviews = oldEntity.PersonalInterviews,EvaluationsTechnicalAndBehavioral=oldEntity.EvaluationsTechnicalAndBehavioral, IsDeleted = true };
                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_15");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }

        }


        public async Task<ServiceOutput> GetAllInterviewAssessmentWeightageConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<InterviewAssessmentWeightageConfigurations, InterviewAssessmentWeightageConfigurationDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }


    }
}
