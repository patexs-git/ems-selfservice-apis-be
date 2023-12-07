using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.RotationPlanPreparation;
using SelfService.Domain.Enum.EMS;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Services.Services.EMSRotationPlanPreparation;
using SelfService.Services.Services.EMSRotationPlanPreparationService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;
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
        private readonly IEMSRepository _emsRepository;

        public EMSRotationPlanPreparationService(IUnitOfWork unitOfWork, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository, IEmployeeExemptionRepository employeeExemptionRepository,
            IMobilityEngineConfigurationRepository emsMobilityEngineConfigurationRepository, IEMSMobIndexConfigRepository emsMobilityIndexConfigurationRepository, IEMSGeneralConfigurationRepository emsGeneralConfigurationRepository,
            IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IEMSRepository emsRepository)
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
            _emsRepository = emsRepository;
        }

        public async Task<ServiceOutput> AddAsync(AddPlanPreparationDto dto)
        {
            var rotationPlanPreparation = new RotationPlanPreparationDto();
            var swappingPlanPreparation = new SwappingPlanPreparationDto();

            switch (dto.PlanType)
            {
                case PlanType.Rotation:
                    rotationPlanPreparation = JsonConvert.DeserializeObject<RotationPlanPreparationDto>(dto.PlanPreparationDetails);
                    break;

                case PlanType.Swapping:
                    swappingPlanPreparation = JsonConvert.DeserializeObject<SwappingPlanPreparationDto>(dto.PlanPreparationDetails);
                    break;

                default:
                    break;
            }
            var mobilityEngineConfiguration = await _emsMobilityEngineConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false);
            if (mobilityEngineConfiguration == null)
            {
                throw new Exception("Mobility Engine Configuration Not Found!");
            }

            var mobilityIndexConfiguration = await _emsMobilityIndexConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false);
            if (mobilityIndexConfiguration == null)
            {
                throw new Exception("Mobility Index Configuration Not Found!");
            }

            //Guid fileId = newPayload.value[0]["attachments"].value[0]["fileId"];
            //string fileNameWithExtension = newPayload.value[0]["attachments"].value[0]["fileName"];
            //var file = await _fileRepository.GetBase64ByFileId(fileId);
            //string data = file.data;
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            //ExcelPackage package = ConvertBase64ToExcelPackage(data);
            //var (rotationPlanCandidateOriginals, rotationPlanCandidateDestinations) = ConvertExcelToRotationPlanCandidates(package);


            #region Integration for plan preparation
            var count = await _emsRotationPlanPreparationRepository.CountAsync(x => x.CreatedById == _userName);
            string id = (++count).ToString() + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var FillDataForIntegration = new RotationPlanDto()
            {
                Id = id,
                Config = new RotationPlanConfig()
                {
                    PositionTitle = mobilityEngineConfiguration?.PositionTitle, // Done
                    EmpExemptedFromRotation = mobilityEngineConfiguration?.EmpExemptedFromRotation, // Done
                    MyProperty3 = true, // plan
                    EmployeeCode = swappingPlanPreparation?.EmployeeId, // plan

                    //BR_selected_candidtes = false, // plan
                    //Candidates = false, // plan

                    BR_garde = true,
                    BR_sector = true,
                    EmployeeCurrentPort = mobilityEngineConfiguration?.EmployeeCurrentPort,
                    Department = mobilityEngineConfiguration?.Department,
                    PreviousEmpViolationAtDestinationPort = mobilityEngineConfiguration?.PreviousEmpViolationAtDestinationPort,

                    //EmpExemptedFromRotation = mobilityEngineConfiguration.EmpExemptedFromRotation,

                    LimitOnNoOfSwapsPerEmp = mobilityEngineConfiguration?.LimitOnNoOfSwapsPerEmp,
                    MaxNoOfSwapperEmp = mobilityEngineConfiguration?.MaxNoOfSwapsPerEmp,
                    MaxPerDept = mobilityEngineConfiguration?.MaxPerDept,
                    Sectors = rotationPlanPreparation?.Sector?.Id,
                    positionTitles = rotationPlanPreparation?.RotationPlanAutoDetails?.jobTitles == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.jobTitles.Select(x => x.Id).ToList(),
                    IcPayGradesLookup = new List<string>() { "34", "35" },
                    supervisorPayGradesLookups = new List<string>() { "38", "39", "40" },
                    Locations = rotationPlanPreparation?.RotationPlanAutoDetails?.Locations == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.Locations.Select(x => x.Id).ToList(),
                    Exemptions = _employeeExemptionRepository.GetEmployeeExemptions().Result.Select(x => x.EmployeeId).ToList(),
                    Grade = mobilityEngineConfiguration?.Grade,
                    IcGradeVariation = mobilityEngineConfiguration?.AllowedDiffInGrade,
                    MinGrade = rotationPlanPreparation?.RotationPlanAutoDetails?.Grade == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.Grade?.Min.ToString(),
                    MaxGrade = rotationPlanPreparation?.RotationPlanAutoDetails?.Grade == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.Grade?.Max.ToString(),
                    RotationPeriod = rotationPlanPreparation?.PlanType.ToString(),
                }
            };
            #endregion

            var result = _emsRepository.RotationEnginePlanPerparation(FillDataForIntegration).Result;

            var employeeExemptionIds = (await _employeeExemptionRepository.GetEmployeeExemptions())?.Select(e => e.EmployeeId);

            var newPlan = new Entities.Entities.EMSRotationPlanPreparation
            {
                RotationType = dto.PlanType.ToString(),
                EMSRotationPlanPreparationDetails = dto.PlanPreparationDetails,
                EmployeeExemptionIds = JsonConvert.SerializeObject(employeeExemptionIds),
                EMSMobilityEngineConfigurationId = mobilityEngineConfiguration.Id,
                EMSMobilityIndexConfigurationId = mobilityIndexConfiguration.Id,
                EMSGeneralConfigurationId = (await _emsGeneralConfigurationRepository.FirstOrDefaultAsync(c => c.IsDeleted == false))?.Id,
                CreatedById = _userName,
                FileName = Path.GetFileName(result.ToString()),
                FilePath = result.ToString()
            };

            var planPreparation = await _emsRotationPlanPreparationRepository.AddAsync(newPlan);

            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new Exception("Error Adding Rotation Plan Preparation");

            var response = new AddPlanPerparationResponse
            {
                Id = planPreparation.Id,
                FileName = planPreparation.FileName,
            };
            return GetResponse(response);
        }

        public async Task<ServiceOutput> GetAsync(GetGridPlanPreparation filter)
        {
            var (count, data) = await _emsRotationPlanPreparationRepository.FindPagedAsync(x => x.CreatedById == filter.UserId, orderBy: c => c.OrderByDescending(c => c.CreatedDate),
                skip: filter.Skip,
                take: filter.Take == 0 ? 10 : filter.Take);

            if (data == null || data.Count() <= 0)
            {
                return GetResponse(null, "ERR_EMS_Internal_47", false);
            }

            var Result = data.Select(x => new GetGridPlanPreparationResponse
            {
                Id = x.Id,
                PlanFileName = x.FileName,
                RotationType = x.RotationType,
                SectorNameEn = x.RotationType == PlanType.Rotation.ToString() ? JsonConvert.DeserializeObject<RotationPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector.NameEn :
                    JsonConvert.DeserializeObject<SwappingPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector?.NameEn,
                SectorNameAr = x.RotationType == PlanType.Rotation.ToString() ? JsonConvert.DeserializeObject<RotationPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector.NameAr :
                    JsonConvert.DeserializeObject<SwappingPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector?.NameAr,
                CreatedDate = x.CreatedDate
            });
            return GetResponse(new { count = count, result = Result });
        }
    }
}
