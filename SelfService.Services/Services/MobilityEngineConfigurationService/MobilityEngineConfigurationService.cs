using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Services.MobilityEngineConfigurationService.DTO;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.MobilityEngineConfigurationService
{
    public class MobilityEngineConfigurationService : CrudService<EMSMobilityEngineConfiguration, MobilityEngineConfigRequest, MobilityEngineConfigResponse>, IMobilityEngineConfigurationService
    {
        private readonly IMobilityEngineConfigurationRepository mobilityEngineConfigurationRepository;
        public MobilityEngineConfigurationService(IMobilityEngineConfigurationRepository mobilityEngineConfigurationRepository,
            IServiceBaseParameter<EMSMobilityEngineConfiguration, Guid?> paramerters)
            : base(paramerters)
        {
            this.mobilityEngineConfigurationRepository = mobilityEngineConfigurationRepository;
        }

        public async Task<ServiceOutput> SaveConfigrations(MobilityEngineConfigRequest model)
        {
            try
            {
                var oldEntity = await Repository.FirstOrDefaultAsync(x => x.IsDeleted == false);
                var entityDto = new MobilityEngineConfigRequest
                {
                    Id = oldEntity.Id,
                    ModifiedDate = DateTime.Now,
                    IsDeleted = true,
                    Department = oldEntity.Department,
                    DummyDemographics = oldEntity.DummyDemographics,
                    EmpExemptedFromRotation = oldEntity.EmpExemptedFromRotation,
                    EmployeeCurrentPort = oldEntity.EmployeeCurrentPort,
                    EmpPreferredPort = oldEntity.EmpPreferredPort,
                    LimitNoOfEmployeesPerDepartment = oldEntity.LimitNoOfEmployeesPerDepartment,
                    PortCPriority = oldEntity.PortCPriority,
                    Grade = oldEntity.Grade,
                    LimitOnNoOfSwapsPerEmp = oldEntity.LimitOnNoOfSwapsPerEmp,
                    MaxNoOfSwapsPerEmp = oldEntity.MaxNoOfSwapsPerEmp,
                    PositionTitle = oldEntity.PositionTitle,
                    PreviousEmpViolationAtDestinationPort = oldEntity.PreviousEmpViolationAtDestinationPort,
                    EMSMobEngineConfigDetail = oldEntity.EMSMobEngineConfigDetail,
                };

                await UpdateAsync(entityDto);

                var result = await AddAsync(model);
                return GetResponse(true, "SUCCESS_15");
            }

            catch (Exception)
            {
                return GetResponse(null, "ERR_EMS_51");
            }

        }


        public async Task<ServiceOutput> GetConfigrations()
        {
            try
            {
                var result = await mobilityEngineConfigurationRepository.GetAllAsync(x => x.IsDeleted == false);
                var existConfig = result.FirstOrDefault();

                var data = Mapper.Map<EMSMobilityEngineConfiguration, MobilityEngineConfigResponse>(existConfig);
                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
}
            
