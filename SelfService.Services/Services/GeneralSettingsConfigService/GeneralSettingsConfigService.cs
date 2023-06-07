using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.GeneralSettingsConfigService.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.GeneralSettingsConfigService
{
    public class GeneralSettingsConfigService : CrudService<GeneralSettingsConfigurations, EditGeneralSettingsConfigDto, GeneralSettingsConfigDto>, IGeneralSettingsConfigService
    {
        #region fields

        private readonly ILogger<GeneralSettingsConfigService> _logger;

        #endregion fields
        public GeneralSettingsConfigService(IServiceBaseParameter<GeneralSettingsConfigurations, Guid?> parameters,
        ILogger<GeneralSettingsConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }

        public async Task<ServiceOutput> EditGeneralSettingsConfig(EditGeneralSettingsConfigDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditGeneralSettingsConfigDto { Id = oldEntity.Id, ModifiedDate = DateTime.Now,
                    AllowedNumOfJobApplication = oldEntity.AllowedNumOfJobApplication,
                    NumOfActiveApplicationAtTime = oldEntity.NumOfActiveApplicationAtTime,
                    JobVacanciesInCurrnetDept=oldEntity.JobVacanciesInCurrnetDept,
                    MinNumOfCandidates=oldEntity.MinNumOfCandidates,
                    IsDeleted = true };
                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(result, "SUCCESS_09");

            }
            catch (Exception ex)
            {

                return GetResponse(null, "ERR_INT_01", false);
            }

        }


        public async Task<ServiceOutput> GetAllGeneralSettingsConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<GeneralSettingsConfigurations, GeneralSettingsConfigDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }

    }
}
