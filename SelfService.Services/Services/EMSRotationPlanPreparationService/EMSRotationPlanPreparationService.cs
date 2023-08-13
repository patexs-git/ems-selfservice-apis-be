using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EMSRotationPlanPreparation;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.EMSRotationPlanPreparationService
{
    public class EMSRotationPlanPreparationService : ServiceResponse, IEMSRotationPlanPreparationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEMSRotationPlanPreparationRepository _emsRotationPlanPreparationRepository;
        private readonly IMobilityEngineConfigurationRepository _emsMobilityEngineConfigurationRepository;
        private readonly IEMSMobIndexConfigRepository _emsMobilityIndexConfigurationRepository;
        private readonly IEMSGeneralConfigurationRepository _emsGeneralConfigurationRepository;

        public EMSRotationPlanPreparationService(IUnitOfWork unitOfWork, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository,
            IMobilityEngineConfigurationRepository emsMobilityEngineConfigurationRepository, IEMSMobIndexConfigRepository emsMobilityIndexConfigurationRepository, IEMSGeneralConfigurationRepository emsGeneralConfigurationRepository)
        {
            _unitOfWork = unitOfWork;
            _emsRotationPlanPreparationRepository = emsRotationPlanPreparationRepository;
            _emsMobilityEngineConfigurationRepository = emsMobilityEngineConfigurationRepository;
            _emsMobilityIndexConfigurationRepository = emsMobilityIndexConfigurationRepository;
            _emsGeneralConfigurationRepository = emsGeneralConfigurationRepository;
        }

        public async Task<ServiceOutput> AddAsync(string rotationPlanPreparation, string userName)
        {
            var oldConfig = await _emsRotationPlanPreparationRepository.GetAsync(c => c.IsDeleted == false);
            if (oldConfig != null)
            {
                oldConfig.IsDeleted = true;
                await _emsRotationPlanPreparationRepository.UpdateAsync(oldConfig);
            }

            var newConfig = new Entities.Entities.EMSRotationPlanPreparation
            {
                EMSRotationPlanPreparationDetails = rotationPlanPreparation,
                EMSMobilityEngineConfigurationId = (await _emsMobilityEngineConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                EMSMobilityIndexConfigurationId = (await _emsMobilityIndexConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                EMSGeneralConfigurationId = (await _emsGeneralConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                CreatedById = userName
            };

            await _emsRotationPlanPreparationRepository.AddAsync(newConfig);

            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new Exception("Error Adding Rotation Plan Preparation");

            return GetResponse(true);
        }

        public async Task<ServiceOutput> GetAsync()
        {
            var config = await _emsRotationPlanPreparationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false);
            if (config == null)
                return GetResponse(null);

            return GetResponse(config.EMSRotationPlanPreparationDetails);
        }
    }
}
