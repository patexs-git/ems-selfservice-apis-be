using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EMSRotationPlanPreparation;
using System;
using System.Linq;
using System.Security.Claims;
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
        private readonly IEmployeeExemptionRepository _employeeExemptionRepository;
        private readonly IMobilityEngineConfigurationRepository _emsMobilityEngineConfigurationRepository;
        private readonly IEMSMobIndexConfigRepository _emsMobilityIndexConfigurationRepository;
        private readonly IEMSGeneralConfigurationRepository _emsGeneralConfigurationRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _userName;

        public EMSRotationPlanPreparationService(IUnitOfWork unitOfWork, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository, IEmployeeExemptionRepository employeeExemptionRepository,
            IMobilityEngineConfigurationRepository emsMobilityEngineConfigurationRepository, IEMSMobIndexConfigRepository emsMobilityIndexConfigurationRepository, IEMSGeneralConfigurationRepository emsGeneralConfigurationRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _emsRotationPlanPreparationRepository = emsRotationPlanPreparationRepository;
            _employeeExemptionRepository = employeeExemptionRepository;
            _emsMobilityEngineConfigurationRepository = emsMobilityEngineConfigurationRepository;
            _emsMobilityIndexConfigurationRepository = emsMobilityIndexConfigurationRepository;
            _emsGeneralConfigurationRepository = emsGeneralConfigurationRepository;
            _httpContextAccessor = httpContextAccessor;
            _userName = _httpContextAccessor.HttpContext.User.FindFirstValue("user");
        }

        public async Task<ServiceOutput> AddAsync(string rotationPlanPreparation)
        {
            var oldPlan = await _emsRotationPlanPreparationRepository.GetAsync(c => c.IsDeleted == false);
            if (oldPlan != null)
            {
                oldPlan.IsDeleted = true;
                await _emsRotationPlanPreparationRepository.UpdateAsync(oldPlan);
            }
            var employeeExemptionIds = (await _employeeExemptionRepository.GetEmployeeExemptions())?.Select(e => e.EmployeeId);

            var newPlan = new Entities.Entities.EMSRotationPlanPreparation
            {
                EMSRotationPlanPreparationDetails = rotationPlanPreparation,
                EmployeeExemptionIds = JsonConvert.SerializeObject(employeeExemptionIds),
                EMSMobilityEngineConfigurationId = (await _emsMobilityEngineConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                EMSMobilityIndexConfigurationId = (await _emsMobilityIndexConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                EMSGeneralConfigurationId = (await _emsGeneralConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                CreatedById = _userName
            };

            await _emsRotationPlanPreparationRepository.AddAsync(newPlan);

            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new Exception("Error Adding Rotation Plan Preparation");

            return GetResponse(true);
        }

        public async Task<ServiceOutput> GetAsync()
        {
            var plan = await _emsRotationPlanPreparationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false);
            if (plan == null)
                return GetResponse(null);

            return GetResponse(plan.EMSRotationPlanPreparationDetails);
        }
    }
}
