using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using SelfService.Services.Services.TasksService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.ScoringEngineConfig
{
    public class ScoringEngineConfigService : CrudService<ScoringEngineConfigurations,AddScoringEngineConfigDto,ScoringEngineConfigDto>,IScoringEngineConfigService
    {
        #region fields

        private readonly ILogger<ScoringEngineConfigService> _logger;

        #endregion fields
        public ScoringEngineConfigService(IServiceBaseParameter<ScoringEngineConfigurations, Guid?> parameters,
        ILogger<ScoringEngineConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }


        public async Task<ServiceOutput> EditScoringEngineConfig(AddScoringEngineConfigDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x=>x.IsDeleted == false);
                var entityDto = new AddScoringEngineConfigDto { Id = oldEntity.Id, ModifiedDate = DateTime.Now , ScoringEnginConfigDetail = oldEntity.ScoringEnginConfigDetail, IsDeleted = true };
                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_15");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }
          
        }


        public async Task<ServiceOutput> GetAllScoringEngineConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<ScoringEngineConfigurations, ScoringEngineConfigDto>(query);
                return GetResponse(data);
            }
            catch(Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }




        public async Task<ScoringEngineConfigrationApplicationRequestDto> GetScoringEngineConfig()
        {
            try
            {

                var scoring = await Repository.GetAsync(s => s.IsDeleted == false);
                var ScoringEngineDB = Newtonsoft.Json.JsonConvert.DeserializeObject<ScoringEngineConfigurationsDto>(scoring.ScoringEnginConfigDetail);

                var location = new List<Location>();
                location.Add(new Location() { name = "A", points = ScoringEngineDB.location.locTypeAValue.ToString() });
                location.Add(new Location() { name = "B", points = ScoringEngineDB.location.locTypeBValue.ToString() });
                location.Add(new Location() { name = "C", points = ScoringEngineDB.location.locTypeCValue.ToString() });
                var commitAndDiscipline = new List<CommitAndDiscipline>();
                commitAndDiscipline.Add(new CommitAndDiscipline() { name = "1", points = ScoringEngineDB.commitAndDiscipline.commitAndDisciplineOneValue.ToString() });
                commitAndDiscipline.Add(new CommitAndDiscipline() { name = "2", points = ScoringEngineDB.commitAndDiscipline.commitAndDisciplineThreeValue.ToString() });
                commitAndDiscipline.Add(new CommitAndDiscipline() { name = "3", points = ScoringEngineDB.commitAndDiscipline.commitAndDisciplineTwoValue.ToString() });

                var durationOfServiceSite = new List<DurationOfServiceSite>();
                durationOfServiceSite.Add(new DurationOfServiceSite() { fromYear = "0", toYear = "5", points = ScoringEngineDB.durationTheServiceSite.durationTheServiceSiteLessFiveValue.ToString() });
                durationOfServiceSite.Add(new DurationOfServiceSite() { fromYear = "5", toYear = "8", points = ScoringEngineDB.durationTheServiceSite.durationTheServiceSiteUpFiveValue.ToString() });
                durationOfServiceSite.Add(new DurationOfServiceSite() { fromYear = "8", toYear = "10", points = ScoringEngineDB.durationTheServiceSite.durationTheServiceSiteUpEightValue.ToString() });


                var perfomEvaluation = new List<PerfomEvaluation>();
                perfomEvaluation.Add(new PerfomEvaluation() { name = "1", points = ScoringEngineDB.perfomEval.perfomEvalRateOneValue.ToString() });
                perfomEvaluation.Add(new PerfomEvaluation() { name = "2", points = ScoringEngineDB.perfomEval.perfomEvalRateTwoValue.ToString() });
                perfomEvaluation.Add(new PerfomEvaluation() { name = "3", points = ScoringEngineDB.perfomEval.perfomEvalRateThreeValue.ToString() });
                perfomEvaluation.Add(new PerfomEvaluation() { name = "4", points = ScoringEngineDB.perfomEval.perfomEvalRateFourValue.ToString() });
                perfomEvaluation.Add(new PerfomEvaluation() { name = "5", points = ScoringEngineDB.perfomEval.perfomEvalRateFiveValue.ToString() });



                var ScoringEngineConfigurations = new ScoringEngineConfigrationApplicationRequestDto()
                {
                    location = location,
                    commitAndDiscipline = commitAndDiscipline,
                    durationOfServiceSite = durationOfServiceSite,
                    performEvaluation = perfomEvaluation,
                };
                return ScoringEngineConfigurations;
            }
            catch (Exception ex)
            {
                return  new ScoringEngineConfigrationApplicationRequestDto();
            }
        }






    }
}
