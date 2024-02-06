using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.RotationPlanPreparation;
using SelfService.Domain.Enum.EMS;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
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
using Youxel.Exceptions;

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
        private readonly IFileRepository _fileRepository;
        private readonly IEMSScoreCriteriaEmployeeConfigurationRepository _emsScoreCriteriaEmployeeConfigurationRepository;
        private readonly IEMSMobilityEngineViolationsRepository _emsMobilityEngineViolationsRepository;

        public EMSRotationPlanPreparationService(IUnitOfWork unitOfWork, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository, IEmployeeExemptionRepository employeeExemptionRepository,
            IMobilityEngineConfigurationRepository emsMobilityEngineConfigurationRepository, IEMSMobIndexConfigRepository emsMobilityIndexConfigurationRepository, IEMSGeneralConfigurationRepository emsGeneralConfigurationRepository,
            IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IEMSRepository emsRepository, IFileRepository fileRepository, IEMSScoreCriteriaEmployeeConfigurationRepository emsScoreCriteriaEmployeeConfigurationRepository,
            IEMSMobilityEngineViolationsRepository emsMobilityEngineViolationsRepository)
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
            _fileRepository = fileRepository;
            _emsScoreCriteriaEmployeeConfigurationRepository = emsScoreCriteriaEmployeeConfigurationRepository;
            _emsMobilityEngineViolationsRepository = emsMobilityEngineViolationsRepository;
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
                    var employee = await _emsRepository.GetEmployeeInfoById(swappingPlanPreparation.EmployeeId);
                    swappingPlanPreparation.Sector = new PlanPreparationDDLDto(employee?.SectorId, employee?.SectorEn, employee?.SectorAr);
                    swappingPlanPreparation.Location = new PlanPreparationDDLDto(employee?.LocationId, employee?.LocationEn, employee?.LocationAr);
                    swappingPlanPreparation.Jobtitle = new PlanPreparationDDLDto(employee?.JobCode, employee?.JobTitleEn, employee?.JobTitleAr);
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

            //if (rotationPlanPreparation.RotationPlanFileUpload != null)
            //{
            //    Guid fileId = rotationPlanPreparation.RotationPlanFileUpload.Id;
            //    string fileNameWithExtension = rotationPlanPreparation.RotationPlanFileUpload.Name;
            //    var file = await _fileRepository.GetBase64ByFileId(fileId);
            //    string data = file.data;
            //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            //    ExcelPackage package = ConvertBase64ToExcelPackages(data);
            //    var rotationPlanCandidates = ConvertExcelToRotationPlanCandidates(package);
            //}

            #region Integration for plan preparation
            var count = await _emsRotationPlanPreparationRepository.CountAsync(x => x.CreatedById == _userName);
            string id = (++count).ToString() + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var employeeSeizureScores = (await _emsScoreCriteriaEmployeeConfigurationRepository.FindAllAsync(s => s.ValidDate >= DateTime.Now,
                                include: src => src.Include(s => s.EMSScoreCriteriaConfiguration)))
                                .Select(c => new SeizureEmployeeScore { EmployeeId = c.EmployeeCode, Score = c.EMSScoreCriteriaConfiguration.Score }).ToList();
            var demographicSheet = new List<MobilityEngineViolationDto>();
            var mobilityEngineViolations = await _emsMobilityEngineViolationsRepository.FindAllAsync();
            if (mobilityEngineViolations.Any())
                demographicSheet = mobilityEngineViolations.Select(c => new MobilityEngineViolationDto
                {
                    EmployeeId = c.EmployeeCode,
                    LocationId = c.Port
                }).ToList();
            var FillDataForIntegration = new RotationPlanDto()
            {
                Id = id,
                Config = new RotationPlanConfig()
                {
                    PositionTitle = mobilityEngineConfiguration?.PositionTitle, // Done
                    EmpExemptedFromRotation = _employeeExemptionRepository.GetEmployeeExemptions().Result.Any(), // Done
                    BR_swap = swappingPlanPreparation?.EmployeeId != null, // plan
                    EmployeeCode = swappingPlanPreparation?.EmployeeId != null ? swappingPlanPreparation?.EmployeeId : null,// plan
                    BR_garde = true,
                    BR_sector = true,
                    BR_location = rotationPlanPreparation?.RotationPlanAutoDetails?.Locations != null ? rotationPlanPreparation?.RotationPlanAutoDetails?.Locations.Any() : null,
                    EmployeeCurrentPort = mobilityEngineConfiguration?.EmployeeCurrentPort,
                    //Department = mobilityEngineConfiguration?.Department,
                    Department = mobilityEngineConfiguration.Department,//request by Yazeed --> change
                    PreviousEmpViolationAtDestinationPort = mobilityEngineConfiguration?.PreviousEmpViolationAtDestinationPort,
                    LimitOnNoOfSwapsPerEmp = mobilityEngineConfiguration?.LimitOnNoOfSwapsPerEmp,
                    MaxNoOfSwapperEmp = mobilityEngineConfiguration?.MaxNoOfSwapsPerEmp,
                    MaxPerDept = mobilityEngineConfiguration?.MaxPerDept,
                    Sectors = dto.PlanType == PlanType.Rotation ? new List<string>() { rotationPlanPreparation?.Sector?.Id } : new List<string>() { swappingPlanPreparation?.Sector?.Id },
                    positionTitles = rotationPlanPreparation?.RotationPlanAutoDetails?.jobTitles == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.jobTitles.Select(x => x.NameEn).ToList(),
                    IcPayGradesLookup = new List<string>() { "34", "35" },
                    supervisorPayGradesLookups = new List<string>() { "38", "39", "40" },
                    Locations = rotationPlanPreparation?.RotationPlanAutoDetails?.Locations == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.Locations.Select(x => x.Id).ToList(),
                    Exemptions = _employeeExemptionRepository.GetEmployeeExemptions()?.Result?.Select(x => x.EmployeeId).ToList(),
                    Grade = mobilityEngineConfiguration?.Grade,
                    IcGradeVariation = mobilityEngineConfiguration?.AllowedDiffInGrade,
                    MinGrade = rotationPlanPreparation?.RotationPlanAutoDetails?.Grade == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.Grade?.Min.ToString(),
                    MaxGrade = rotationPlanPreparation?.RotationPlanAutoDetails?.Grade == null ? null : rotationPlanPreparation?.RotationPlanAutoDetails?.Grade?.Max.ToString(),
                    RotationPeriod = dto.PlanType == PlanType.Rotation ? rotationPlanPreparation.RotationPeriod.ToString() : null,
                    BR_selected_candidtes = rotationPlanPreparation?.EmployeesToBeRotated == EmployeesToBeRotatedType.Upload,
                    //Candidates =  null,
                    Candidates = rotationPlanPreparation?.EmployeesToBeRotated == EmployeesToBeRotatedType.Upload ? await GetRotationPlanEmployeesUploaded(rotationPlanPreparation.RotationPlanFileUpload.Id) : null,
                    SeizureEmployeeScores = employeeSeizureScores,

                    EmpexemptedFromRotation = mobilityEngineConfiguration?.EmpExemptedFromRotation, // Done 
                    EmpPreferredPort = mobilityEngineConfiguration?.EmpPreferredPort,
                    ExemptionPeriod = mobilityEngineConfiguration.ExemptionPeriod, // pending
                    //MaxNoAssignmentsPerYear = // pending
                    //MaxPercentagePerDept = mobilityEngineConfiguration.MaxPerDept,  // duplicated
                    AllowRotationForSameJobFamily = mobilityEngineConfiguration.MobilityIndex,
                    NoOfEmployees = rotationPlanPreparation.NumOfEmployees,
                    DemographicSheet = demographicSheet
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
                FileName = Path.GetFileName(result?.ToString()),
                FilePath = result?.ToString(),
                RotationPlanPreparationConfig = FillDataForIntegration.ToJson(),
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
                FileId = x.FileId,
                RotationType = x.RotationType,
                SectorNameEn = x.RotationType == PlanType.Rotation.ToString() ? JsonConvert.DeserializeObject<RotationPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector.NameEn :
                    JsonConvert.DeserializeObject<SwappingPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector?.NameEn,
                SectorNameAr = x.RotationType == PlanType.Rotation.ToString() ? JsonConvert.DeserializeObject<RotationPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector.NameAr :
                    JsonConvert.DeserializeObject<SwappingPlanPreparationDto>(x.EMSRotationPlanPreparationDetails).Sector?.NameAr,
                CreatedDate = x.CreatedDate
            });
            return GetResponse(new { count = count, result = Result });
        }

        public async Task<ServiceOutput> UpdateRotationPlanFileId(UpdateRotationPlanFileIdDto dto)
        {
            var rotationPlan = await _emsRotationPlanPreparationRepository.GetAsync(p => p.FileName == dto.FileName);
            if (rotationPlan is null)
                throw new EntityNotFoundException($"rotation plan with file name: {dto.FileName} not found!");

            rotationPlan.FileId = dto.FileId;
            await _emsRotationPlanPreparationRepository.UpdateAsync(rotationPlan);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new Exception("Error Updating Rotation Plan Preparation");

            return GetResponse(true);
        }


        #region Helper
        private ExcelPackage ConvertBase64ToExcelPackages(string base64String)
        {
            // Decode the Base64 string to byte array
            byte[] bytes = Convert.FromBase64String(base64String);

            // Create a new MemoryStream with the byte array
            using (var memoryStream = new MemoryStream(bytes))
            {
                // Load the Excel package from the MemoryStream
                var package = new ExcelPackage(memoryStream);
                return package;
            }
        }
        private List<GetRotationPlanCandidateDto> ConvertExcelToRotationPlanCandidates(ExcelPackage packagefile)
        {
            var EmployeesCandidates = new List<GetRotationPlanCandidateDto>();

            using (var package = packagefile)
            {
                var originalWorksheet = package.Workbook.Worksheets["Employees"]; // Assuming the data is in the first worksheet

                int employeesIdCount = originalWorksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= employeesIdCount; row++) // Assuming the first row is the header
                {
                    var employeeId = originalWorksheet.Cells[row, 1].Value?.ToString().Trim();
                    var positionCode = originalWorksheet.Cells[row, 2].Value?.ToString().Trim();
                    if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(positionCode))
                        continue;

                    EmployeesCandidates.Add(new GetRotationPlanCandidateDto
                    {
                        // Assuming the data is in columns A, B, and C
                        EmployeeId = employeeId,
                        PositionCode = positionCode
                    });
                }
            }

            return EmployeesCandidates;
        }
        #endregion

        #region Helper A
        private async Task<List<string>> GetRotationPlanEmployeesUploaded(Guid fileId)
        {
            var file = await _fileRepository.GetBase64ByFileId(fileId);
            string data = file.data;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            ExcelPackage package = ConvertBase64ToExcelPackage(data);

            var employeeIds = new List<string>();

            using (package)
            {
                var originalWorksheet = package.Workbook.Worksheets["Employees"]; // Assuming the data is in the first worksheet

                int originalRowCount = originalWorksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= originalRowCount; row++) // Assuming the first row is the header
                {
                    var employeeId = originalWorksheet.Cells[row, 1].Value?.ToString().Trim();
                    if (string.IsNullOrEmpty(employeeId))
                        continue;

                    employeeIds.Add(employeeId);
                }

                return employeeIds;
            }
        }
        private ExcelPackage ConvertBase64ToExcelPackage(string base64String)
        {
            // Decode the Base64 string to byte array
            byte[] bytes = Convert.FromBase64String(base64String);

            // Create a new MemoryStream with the byte array
            using (var memoryStream = new MemoryStream(bytes))
            {
                // Load the Excel package from the MemoryStream
                var package = new ExcelPackage(memoryStream);
                return package;
            }
        }
        #endregion

    }
}
