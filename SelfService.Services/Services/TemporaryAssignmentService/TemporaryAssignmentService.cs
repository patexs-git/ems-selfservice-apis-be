using SelfService.Entities.Entities;
using SelfService.Services.InternalServices.TemporaryAssignmentService.DTO;
using SelfService.Services.InternalServices.TemporaryAssignmentService;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices;
using SelfService.Domain.Abstraction;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.TemporaryAssignmentService
{
    public class TemporaryAssignmentService: CrudService<TemporaryAssignmentConfiguration, TemporaryAssignmentDTO, TemporaryAssignmentDTO>, ITemporaryAssignmentService
    {
        private readonly ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository;
        public TemporaryAssignmentService(ITemporaryAssignmentConfigurationRepository temporaryAssignmentConfigurationRepository,
            IServiceBaseParameter<TemporaryAssignmentConfiguration, Guid?> parameters
            ) : base(parameters)

        {
            this.temporaryAssignmentConfigurationRepository = temporaryAssignmentConfigurationRepository;
        }

        public async Task<ServiceOutput> SaveConfigrations(TemporaryAssignmentDTO model)
        {
            if (model.MaxWorkDayOfTransfer <= 0)
            {
                return GetResponse(null, "ERR_EMS_CANNOT_ZERO", false);
            }
            if (model.MaxNumberOfTransfer <= 0)
            {
                return GetResponse(null, "ERR_EMS_CANNOT_ZERO", false);
            }
            var res = await UpdateAsync(model);
            if (res == null)
                return GetResponse(null, "ERR_EMS_51", false);

            return GetResponse(true, "SUCCESS_15");
        }

        public async Task<ServiceOutput> GetConfigrations()
        {
            var result = await temporaryAssignmentConfigurationRepository.GetAllAsync();
            var existConfig = result.FirstOrDefault();

            var data = Mapper.Map<TemporaryAssignmentConfiguration, TemporaryAssignmentDTO>(existConfig);
            return GetResponse(data);
        }
    }
}
