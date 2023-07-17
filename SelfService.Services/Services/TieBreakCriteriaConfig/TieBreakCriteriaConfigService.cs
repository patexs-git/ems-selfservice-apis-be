using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using SelfService.Services.Services.TieBreakCriteriaConfig.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.TieBreakCriteriaConfig
{
    public class TieBreakCriteriaConfigService : CrudService<TieBreakCriteriaConfigurations, EditTieBreakCriteriaConfigDto, TieBreakCriteriaConfigDto>, ITieBreakCriteriaConfigService
    {
        #region fields

        private readonly ILogger<TieBreakCriteriaConfigService> _logger;

        #endregion fields
        public TieBreakCriteriaConfigService(IServiceBaseParameter<TieBreakCriteriaConfigurations, Guid?> parameters,
        ILogger<TieBreakCriteriaConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }

        public async Task<ServiceOutput> EditTieBreakCriteriaConfig(EditTieBreakCriteriaConfigDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditTieBreakCriteriaConfigDto { Id = oldEntity.Id, 
                    TotalPercentageYearOfExperienceInZatca=oldEntity.TotalPercentageYearOfExperienceInZatca,
                    TotalPercentageOfLevelEducation=oldEntity.TotalPercentageOfLevelEducation,
                    AveragePercentagePerformanceLastTwoYear=oldEntity.AveragePercentagePerformanceLastTwoYear,
                    ModifiedDate = DateTime.Now, 
                    TieBreakCriteriaConfigDetail = oldEntity.TieBreakCriteriaConfigDetail, IsDeleted = true };

                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_15");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }

        }

        public async Task<ServiceOutput> GetAllTieBreakCriteriaConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<TieBreakCriteriaConfigurations, TieBreakCriteriaConfigDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }




        public async Task<TieBreakScoringConfigrationApplicationRequestDto> GetScoringEngineConfig()
        {
            try
            {

                var scoring = await Repository.GetAsync(s => s.IsDeleted == false);
                var ScoringEngineDB = Newtonsoft.Json.JsonConvert.DeserializeObject<TieBreakScoringConfigurationsDto>(scoring.TieBreakCriteriaConfigDetail);
                var levels = new List<EducationLevel>();
                foreach (var item in ScoringEngineDB.levelEducation)
                {
                    levels.Add(new EducationLevel() {sapId = item.education.sapId, hierarchyId=item.education.hierarchyId,  nameEn = item.education.nameEn, points = item.points.ToString() });

                }
                var experencies = new List<TenureInZatca>();
                foreach (var item in ScoringEngineDB.yearsExperience)
                {
                    experencies.Add(new TenureInZatca() { fromYear = item.fromYear.ToString(), toYear = item.toYear.ToString(), points = item.points.ToString() });
                }
             


                var ScoringEngineConfigurations = new TieBreakScoringConfigrationApplicationRequestDto()
                {
                    weightage =new Weightage() 
                    { educationLevel= ScoringEngineDB.mainPercentageTieBreakCriteriaConfig.levelEducationPercentage.ToString()
                    ,averagePerformanceInLastTwoYears= ScoringEngineDB.mainPercentageTieBreakCriteriaConfig.averagePerformanceInTheLastTwoYears.ToString(),
                    tenureInZatca=ScoringEngineDB.mainPercentageTieBreakCriteriaConfig.totalYearsExperience.ToString()} ,
                    educationLevel = levels,
                    tenureInZatca = experencies,

                };
                return ScoringEngineConfigurations;
            }
            catch (Exception ex)
            {
                return new TieBreakScoringConfigrationApplicationRequestDto();
            }
        }

    }
}
