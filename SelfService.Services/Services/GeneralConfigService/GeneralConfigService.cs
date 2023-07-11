using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Services.GeneralConfigService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.GeneralConfigService
{
    public class GeneralConfigService : CrudService<GeneralConfiguration, GeneralConfigDTO, GeneralConfigDTO>, IGeneralConfigService
    {
        private readonly IGeneralConfigurationRepository generalConfigurationRepository;
        public GeneralConfigService(IGeneralConfigurationRepository generalConfigurationRepository,
            IServiceBaseParameter<GeneralConfiguration, Guid?> parameters) : base(parameters)
        {
            this.generalConfigurationRepository = generalConfigurationRepository;
        }
        
        public async Task<ServiceOutput> GetGeneralConfiguration()
        {
            var result = await generalConfigurationRepository.GetAllAsync();
            var existConfig = result.FirstOrDefault();

            var data = Mapper.Map<GeneralConfiguration, GeneralConfigDTO>(existConfig);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> SaveGeneralConfiguration(GeneralConfigDTO dto)
        {
            var res = await UpdateAsync(dto);

            if (res == null)
                return GetResponse(null, "ERR_EMS_51", false);

            return GetResponse(true, "SUCCESS_15");
            
        }
    }
}
