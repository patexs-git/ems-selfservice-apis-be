using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SLARequirementsConfigService.Dto;
using System;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.SLARequirementsConfigService
{
    public class SLARequirementsConfigService : CrudService<SLARequirementsConfigurations, EditSLARequirementsConfigDto, SLARequirementsConfigDto>, ISLARequirementsConfigService
    {
        #region fields

        private readonly ILogger<SLARequirementsConfigService> _logger;

        #endregion fields
        public SLARequirementsConfigService(IServiceBaseParameter<SLARequirementsConfigurations, Guid?> parameters,
        ILogger<SLARequirementsConfigService> logger) : base(parameters)
        {
            _logger = logger;
        }
        public async Task<ServiceOutput> EditSLARequirementsConfig(EditSLARequirementsConfigDto model)
        {
            try
            {
                //the best practice is SingleOrDefault but it is limitation from Youxl
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EditSLARequirementsConfigDto
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,
                    SLARequirementDetails = oldEntity.SLARequirementDetails,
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


        public async Task<ServiceOutput> GetAllSLARequirementsConfig()
        {
            try
            {
                var query = Repository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data =
                    Mapper.Map<SLARequirementsConfigurations, SLARequirementsConfigDto>(query);
                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
}
