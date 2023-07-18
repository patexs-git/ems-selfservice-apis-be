using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSMobIndexConfigService.DTO;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSMobIndexConfigService
{
    public class EMSMobIndexConfigService : CrudService<EMSMobilityIndexConfiguration, EMSMobIndexConfigRequest, EMSMobIndexConfigResponse>, IEMSMobIndexConfigService
    {
        public EMSMobIndexConfigService(IServiceBaseParameter<EMSMobilityIndexConfiguration, Guid?> parameters) : base(parameters)
        {

        }

        public async Task<ServiceOutput> EditMobIndexConfig(EMSMobIndexConfigRequest model)
        {
            try
            {
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EMSMobIndexConfigRequest
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,
                    EMSMobIndexConfigDetail = oldEntity.EMSMobIndexConfigDetail,
                    IsDeleted = true
                };
                await UpdateAsync(entityDto);

                var result = AddAsync(model);
                return GetResponse(result, "SUCCESS_15");
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<ServiceOutput> GetAllMobIndexConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();
                var data = Mapper.Map<EMSMobilityIndexConfiguration, EMSMobIndexConfigResponse>(query);
                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

        public async Task<EMSMobilityIndexConfiguApplicationRequestDTO> GetMobIndexConfig()
        {
            try
            {
                var existEntity = await Repository.GetAsync(s => s.IsDeleted == false);
                var MobIndex = Newtonsoft.Json.JsonConvert.DeserializeObject<EMSMobilityIndexDto>(existEntity.EMSMobIndexConfigDetail);

                var location = new List<LocationTypeABC>();
                location.Add(new LocationTypeABC() { name = "A", points = MobIndex.locationDto.locTypeAValue.ToString() });
                location.Add(new LocationTypeABC() { name = "B", points = MobIndex.locationDto.locTypeBValu.ToString() });
                location.Add(new LocationTypeABC() { name = "C", points = MobIndex.locationDto.locTypeCValue.ToString() });

                var performEvalution = new List<PerfomanceEvaluation>();
                performEvalution.Add(new PerfomanceEvaluation() { name = "1", points = MobIndex.performEvaluationDto.perfomEvalRateOneValue.ToString() });
                performEvalution.Add(new PerfomanceEvaluation() { name = "2", points = MobIndex.performEvaluationDto.perfomEvalRateTwoValue.ToString() });
                performEvalution.Add(new PerfomanceEvaluation() { name = "3", points = MobIndex.performEvaluationDto.perfomEvalRateThreeValue.ToString() });
                performEvalution.Add(new PerfomanceEvaluation() { name = "4", points = MobIndex.performEvaluationDto.perfomEvalRateFourValue.ToString() });
                performEvalution.Add(new PerfomanceEvaluation() { name = "5", points = MobIndex.performEvaluationDto.perfomEvalRateFiveValue.ToString() });

                var durationOfServiceSite = new List<DurationOfServiceSiteLocation>();
                durationOfServiceSite.Add(new DurationOfServiceSiteLocation() { fromYear = "0", toYear = "5", points = MobIndex.durationOfServiceSiteDto.durationTheServiceSiteLessFiveValue.ToString() });
                durationOfServiceSite.Add(new DurationOfServiceSiteLocation() { fromYear = "5", toYear = "8", points = MobIndex.durationOfServiceSiteDto.durationTheServiceSiteUpFiveValue.ToString() });
                durationOfServiceSite.Add(new DurationOfServiceSiteLocation() { fromYear = "8", toYear = "10", points = MobIndex.durationOfServiceSiteDto.durationTheServiceSiteUpEightValue.ToString() });

                var commitAndDiscipline = new List<CommitmentAndDiscipline>();
                commitAndDiscipline.Add(new CommitmentAndDiscipline() { name = "1", points = MobIndex.commitAndDisciplineDto.commitAndDisciplineOneValue.ToString() });
                commitAndDiscipline.Add(new CommitmentAndDiscipline() { name = "2", points = MobIndex.commitAndDisciplineDto.commitAndDisciplineThreeValue.ToString() });
                commitAndDiscipline.Add(new CommitmentAndDiscipline() { name = "3", points = MobIndex.commitAndDisciplineDto.commitAndDisciplineTwoValue.ToString() });

                var durationOfServiceZatca = new List<DurationOfServiceZatca>();
                durationOfServiceZatca.Add(new DurationOfServiceZatca() { fromYear = "1", points = MobIndex.durationOfServiceZatcaDto.durationTheServiceZatcaLessFiveValue.ToString() });
                durationOfServiceZatca.Add(new DurationOfServiceZatca() { fromYear = "2", points = MobIndex.durationOfServiceZatcaDto.durationTheServiceZatcaUpFiveValue.ToString() });
                durationOfServiceZatca.Add(new DurationOfServiceZatca() { fromYear = "3", points = MobIndex.durationOfServiceZatcaDto.durationTheServiceZatcaUpEightValue.ToString() });

                var Result = new EMSMobilityIndexConfiguApplicationRequestDTO()
                {
                    location = location,
                    performEvaluation = performEvalution,
                    durationOfServiceSite = durationOfServiceSite,
                    commitAndDiscipline = commitAndDiscipline,
                    durationOfServiceZatca = durationOfServiceZatca,
                };

                return Result;
            }
            catch (Exception)
            {
                return new EMSMobilityIndexConfiguApplicationRequestDTO();
            }
        }
    }
}
