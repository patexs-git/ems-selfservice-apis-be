using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSGeneralConfigService.DTO;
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
    public class EMSGeneralConfigService : CrudService<EMSGeneralConfiguration, EMSGeneralConfigRequest, EMSGeneralConfigResponse>, IEMSGeneralConfigService
    {
        private readonly IEMSGeneralConfigurationRepository emsgeneralConfigurationRepository;
        public EMSGeneralConfigService(IEMSGeneralConfigurationRepository emsgeneralConfigurationRepository,
            IServiceBaseParameter<EMSGeneralConfiguration, Guid?> parameters) : base(parameters)
        {
            this.emsgeneralConfigurationRepository = emsgeneralConfigurationRepository;
        }

        public async Task<ServiceOutput> GetEMSGeneralConfiguration()
        {
            try
            {
                var result = await emsgeneralConfigurationRepository.GetAllAsync(x => x.IsDeleted == false);
                var existConfig = result.FirstOrDefault();

                var data = Mapper.Map<EMSGeneralConfiguration, EMSGeneralConfigResponse>(existConfig);
                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_51");
            }
        }

        public async Task<ServiceOutput> SaveEMSGeneralConfiguration(EMSGeneralConfigRequest dto)
        {
            try
            {
                if (dto.MaxPercentagePerDept > 100)
                    return GetResponse(null, "ERR_EMS_51");

                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new EMSGeneralConfigRequest
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,
                    IsDeleted = true,
                    MaxNoAssignmentsPerYear = oldEntity.MaxNoAssignmentsPerYear,
                    MinGrade = oldEntity.MinGrade,
                    MaxPercentagePerDept = oldEntity.MaxPercentagePerDept,
                    NoDaysBeforeEnd = oldEntity.NoDaysBeforeEnd,
                };

                await UpdateAsync(entityDto);
                dto.Id = null;
                var result = AddAsync(dto);

                return GetResponse(true, "SUCCESS_15");
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_51", false);
            }
        }
    }
}
