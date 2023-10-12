using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Services.Services.EMSRotationPlanPreparation;
using SelfService.Services.Services.EMSRotationPlanPreparationService.Dto;
using ServiceStack;
using System;
using System.Configuration;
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
        private readonly string _fileDownload;
        private readonly IConfiguration _configuration;

        public EMSRotationPlanPreparationService(IUnitOfWork unitOfWork, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository, IEmployeeExemptionRepository employeeExemptionRepository,
            IMobilityEngineConfigurationRepository emsMobilityEngineConfigurationRepository, IEMSMobIndexConfigRepository emsMobilityIndexConfigurationRepository, IEMSGeneralConfigurationRepository emsGeneralConfigurationRepository,
            IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _emsRotationPlanPreparationRepository = emsRotationPlanPreparationRepository;
            _employeeExemptionRepository = employeeExemptionRepository;
            _emsMobilityEngineConfigurationRepository = emsMobilityEngineConfigurationRepository;
            _emsMobilityIndexConfigurationRepository = emsMobilityIndexConfigurationRepository;
            _emsGeneralConfigurationRepository = emsGeneralConfigurationRepository;
            _httpContextAccessor = httpContextAccessor;
            _userName = _httpContextAccessor.HttpContext.User.FindFirstValue("user");
            _configuration = configuration;
        }

        public async Task<ServiceOutput> AddAsync(AddPlanPreparationDto dto)
        {
            var employeeExemptionIds = (await _employeeExemptionRepository.GetEmployeeExemptions())?.Select(e => e.EmployeeId);

            var newPlan = new Entities.Entities.EMSRotationPlanPreparation
            {
                RotationType = dto.PlanType.ToString(),
                EMSRotationPlanPreparationDetails = dto.PlanPreparationDetails,
                EmployeeExemptionIds = JsonConvert.SerializeObject(employeeExemptionIds),
                EMSMobilityEngineConfigurationId = (await _emsMobilityEngineConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                EMSMobilityIndexConfigurationId = (await _emsMobilityIndexConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                EMSGeneralConfigurationId = (await _emsGeneralConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                CreatedById = _userName
            };

            var planPreparation = await _emsRotationPlanPreparationRepository.AddAsync(newPlan);

            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new Exception("Error Adding Rotation Plan Preparation");

            return GetResponse(planPreparation.Id);
        }

    }
}
