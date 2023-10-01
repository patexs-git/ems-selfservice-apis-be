using Microsoft.EntityFrameworkCore;
using MoreLinq;
using Newtonsoft.Json;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.RotationPlanPreparation;
using SelfService.Domain.Enum;
using SelfService.Domain.Enum.EMS;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.InternalServices.EMSRotationRequestInternalService
{
    public class EMSRotationRequestInternalService : IEMSRotationRequestInternalService
    {
        private readonly IFileRepository _fileRepository;
        private readonly IEMSRotationPlanPreparationRepository _emsRotationPlanPreparationRepository;
        private readonly IEMSRotationRequestRepository _emsRotationRequestRepository;
        private readonly IEMSRotationCandidateRepository _emsRotationCandidateRepository;
        private readonly IEMSRotationCandidateDestinationRepository _emsRotationCandidateDestinationRepository;
        private readonly IEMSRepository _emsRepository;
        private readonly ISpecialCircuTransferRequestInternalServices _specialCircuTransferRequestInternalServices;
        private readonly IEMSScoreCriteriaEmployeeConfigurationRepository _emsScoreCriteriaEmployeeConfigurationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public EMSRotationRequestInternalService(IFileRepository fileRepository, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository,
            IEMSRotationRequestRepository emsRotationRequestRepository, IEMSRotationCandidateRepository emsRotationCandidateRepository,
            IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository, IEMSRepository emsRepository,
            ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices,
            IEMSScoreCriteriaEmployeeConfigurationRepository emsScoreCriteriaEmployeeConfigurationRepository, IUnitOfWork unitOfWork)
        {
            _fileRepository = fileRepository;
            _emsRotationPlanPreparationRepository = emsRotationPlanPreparationRepository;
            _emsRotationRequestRepository = emsRotationRequestRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _emsRepository = emsRepository;
            _specialCircuTransferRequestInternalServices = specialCircuTransferRequestInternalServices;
            _emsScoreCriteriaEmployeeConfigurationRepository = emsScoreCriteriaEmployeeConfigurationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> AddRotationRequest(Request request)
        {
            try
            {
                if (request == null)
                    throw new YouxelException("Request Not Found!");
                var payload = JsonConvert.DeserializeObject<InitiateRequestDto[]>(request.SubmittedRowDataJson);
                var newPayload = payload.FirstOrDefault(p => p.name.ToLower().StartsWith("new"));

                Guid fileId = newPayload.value[0]["attachments"].value[0]["fileId"];
                string fileNameWithExtension = newPayload.value[0]["attachments"].value[0]["fileName"];
                var file = await _fileRepository.GetBase64ByFileId(fileId);
                string data = file.data;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                ExcelPackage package = ConvertBase64ToExcelPackage(data);
                var (rotationPlanCandidateOriginals, rotationPlanCandidateDestinations) = ConvertExcelToRotationPlanCandidates(package);

                // workaround to relate rotation request with plan preparation
                string fileName = fileNameWithExtension.Substring(0, fileNameWithExtension.LastIndexOf("."));
                var isGuid = Guid.TryParse(fileName, out Guid planPreparationId);
                bool hasPlanPreparation = false;
                var planPreparation = new EMSRotationPlanPreparation();
                var rotationPlanPreparation = new RotationPlanPreparationDto();
                var swappingPlanPreparation = new SwappingPlanPreparationDto();
                var employeeSelectedInSwapping = new EmployeeInfo();

                if (isGuid)
                {
                    planPreparation = await _emsRotationPlanPreparationRepository.FindAsync(planPreparationId);
                    if (planPreparation != null && Enum.TryParse<PlanType>(planPreparation.RotationType, true, out PlanType planType))
                    {
                        hasPlanPreparation = true;
                        switch (planType)
                        {
                            case PlanType.Rotation:
                                rotationPlanPreparation = JsonConvert.DeserializeObject<RotationPlanPreparationDto>(planPreparation.EMSRotationPlanPreparationDetails);
                                break;

                            case PlanType.Swapping:
                                swappingPlanPreparation = JsonConvert.DeserializeObject<SwappingPlanPreparationDto>(planPreparation.EMSRotationPlanPreparationDetails);
                                break;

                            default:
                                break;
                        }
                    }
                    if (rotationPlanPreparation.Sector?.Id == null)
                    {
                        employeeSelectedInSwapping = await _emsRepository.GetEmployeeInfoById(swappingPlanPreparation.EmployeeId);
                    }
                }

                string effectiveDateStr = newPayload.value[0]["effectiveDate"];
                string description = newPayload.value[0]["description"];

                var rotationRequest = await _emsRotationRequestRepository.FirstOrDefaultAsync(c => c.RequestId == request.Id,
                        include: src => src.Include(c => c.EMSRotationCandidates).ThenInclude(c => c.EMSRotationCandidateDestination), disableTracking: false);
                bool isNewRotationRequst = false;
                if (rotationRequest == null)
                {
                    isNewRotationRequst = true;
                    rotationRequest = new EMSRotationRequest
                    {
                        Id = Guid.NewGuid(),
                        RequestId = request.Id,
                        RequestOrder = request.RequestOrder,
                        CreatedByEmpId = request.CreatedByEmpId,
                        CreatedByEmpEmail = request.CreatedByEmail,
                        EffectiveDate = DateTime.ParseExact(effectiveDateStr, "dd/MM/yyyy", null),
                        Description = description,
                        EMSRotationPlanPreparationId = hasPlanPreparation ? planPreparation.Id : (Guid?)null,
                        RequestType = hasPlanPreparation ? planPreparation.RotationType : null,
                        NumberOfEmployees = rotationPlanPreparation.NumOfEmployees,
                        RotationPeriodType = hasPlanPreparation ? (swappingPlanPreparation != null ? rotationPlanPreparation.RotationPeriod.ToString() : null) : null,
                        SectorId = hasPlanPreparation ? (rotationPlanPreparation.Sector?.Id ?? swappingPlanPreparation.Sector?.Id ?? employeeSelectedInSwapping?.SectorId) : null,
                        SectorEn = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameEn ?? swappingPlanPreparation.Sector?.NameEn ?? employeeSelectedInSwapping?.SectorEn) : null,
                        SectorAr = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameAr ?? swappingPlanPreparation.Sector?.NameAr ?? employeeSelectedInSwapping?.SectorAr) : null,
                        EMSRotationCandidates = new List<EMSRotationCandidate>(),
                    };
                }
                else //update (delete old rotation candidates)
                {
                    isNewRotationRequst = false;

                    rotationRequest.EffectiveDate = DateTime.ParseExact(effectiveDateStr, "dd/MM/yyyy", null);
                    rotationRequest.Description = description;
                    rotationRequest.EMSRotationPlanPreparationId = hasPlanPreparation ? planPreparation.Id : (Guid?)null;
                    rotationRequest.RequestType = hasPlanPreparation ? planPreparation.RotationType : null;
                    rotationRequest.NumberOfEmployees = rotationPlanPreparation.NumOfEmployees;
                    rotationRequest.RotationPeriodType = hasPlanPreparation ? (swappingPlanPreparation != null ? rotationPlanPreparation.RotationPeriod.ToString() : null) : null;
                    rotationRequest.SectorId = hasPlanPreparation ? (rotationPlanPreparation.Sector?.Id ?? swappingPlanPreparation.Sector?.Id ?? employeeSelectedInSwapping?.SectorId) : null;
                    rotationRequest.SectorEn = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameEn ?? swappingPlanPreparation.Sector?.NameEn ?? employeeSelectedInSwapping?.SectorEn) : null;
                    rotationRequest.SectorAr = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameAr ?? swappingPlanPreparation.Sector?.NameAr ?? employeeSelectedInSwapping?.SectorAr) : null;
                    rotationRequest.EMSRotationCandidates = new List<EMSRotationCandidate>();
                }
                var errors = new List<string>();
                foreach (var candidate in rotationPlanCandidateOriginals)
                {
                    if (string.IsNullOrWhiteSpace(candidate.EmployeeId) || string.IsNullOrWhiteSpace(candidate.PositionCode)) continue;

                    var candidateDestination = rotationPlanCandidateDestinations.FirstOrDefault(d => d.EmployeeId == candidate.EmployeeId);
                    if (candidateDestination == null || string.IsNullOrWhiteSpace(candidateDestination.PositionCode))
                        continue;

                    candidate.EmployeeId = candidate.EmployeeId.Trim();
                    var employeeOriginalData = await _emsRepository.GetEmployeeInfoById(candidate.EmployeeId);
                    if (employeeOriginalData == null)
                    {
                        errors.Add($"Employee Info For {candidate.EmployeeId} Not Found!");
                        continue;
                    }

                    candidate.PositionCode = candidate.PositionCode.Trim();
                    var jobOriginalData = await _emsRepository.GetJobInfoByPositionId(candidate.PositionCode);
                    if (jobOriginalData == null)
                    {
                        errors.Add($"Original Position Info For {candidate.PositionCode} Not Found!");
                        continue;
                    }

                    //candidateDestination.EmployeeId = candidateDestination.EmployeeId.Trim();
                    //var employeeDestinationData = await _emsRepository.GetEmployeeInfoById(candidateDestination.EmployeeId);
                    //if (employeeDestinationData == null) continue;

                    candidateDestination.PositionCode = candidateDestination.PositionCode.Trim();
                    var jobDestinationData = await _emsRepository.GetJobInfoByPositionId(candidateDestination.PositionCode);
                    if (jobDestinationData == null)
                    {
                        errors.Add($"Destination Position Info For {candidateDestination.PositionCode} Not Found!");
                        continue;
                    }

                    var rotationCandidateId = Guid.NewGuid();
                    var hrbpFocalPoint = (await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto
                    {
                        SectorId = employeeOriginalData.SectorId,
                        GeneralDepId = employeeOriginalData.GeneralDepartmentId,
                        DepartmentId = employeeOriginalData.DepartmentId,
                        DivisionId = employeeOriginalData.DivisionId,
                        JobTitelId = PendingOn.EMSHRBusinessPartner
                    }))?.FocalPoint?.Id;
                    if (string.IsNullOrWhiteSpace(hrbpFocalPoint))
                    {
                        errors.Add($"HRBP Focal Point For Employee {candidate.EmployeeId} Not Found!");
                        continue;
                    }

                    var compensationFocalPoint = (await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto
                    {
                        SectorId = employeeOriginalData.SectorId,
                        GeneralDepId = employeeOriginalData.GeneralDepartmentId,
                        DepartmentId = employeeOriginalData.DepartmentId,
                        DivisionId = employeeOriginalData.DivisionId,
                        JobTitelId = PendingOn.EMSCompensation,
                    }))?.FocalPoint?.Id;
                    if (string.IsNullOrWhiteSpace(compensationFocalPoint))
                    {
                        errors.Add($"Compensation Focal Point For Employee {candidate.EmployeeId} Not Found!");
                        continue;
                    }

                    var hrData = new HRFutureInfoDto
                    {
                        EmployeeId = candidate.EmployeeId,
                        EffectiveDate = rotationRequest.EffectiveDate,
                        LocationId = jobDestinationData.LocationId,
                        LocationAr = jobDestinationData.LocationAr,
                        LocationEn = jobDestinationData.LocationEn,
                        FutureManagerId = jobDestinationData.ManagerId,
                        FutureManagerAr = jobDestinationData.ManagerNameAr,
                        FutureManagerEn = jobDestinationData.ManagerNameEn,
                    };

                    var employeeCompensation = await _emsRepository.GetCompensationInfoByEmployeeId(candidate.EmployeeId);
                    if (employeeCompensation == null)
                    {
                        errors.Add($"Compensation Data For Employee {candidate.EmployeeId} Not Found!");
                        continue;
                    }
                    var currentCompensationData = new CurrentEmployeeCompensationDto
                    {
                        Grade = employeeCompensation?.Grade,
                        BasicSalary = float.TryParse(employeeCompensation?.BasicSalary, out float basicSalary) ? basicSalary : 0,
                        DistantLocationAllowance = float.TryParse(employeeCompensation?.DistantLocationAllowance, out float distantLocationAllowance) ? distantLocationAllowance : 0,
                        FieldPortAllowance = float.TryParse(employeeCompensation?.FieldPortAllowance, out float fieldPortAllowance) ? fieldPortAllowance : 0,
                        HousingAllowance = float.TryParse(employeeCompensation?.HousingAllowance, out float housingAllowance) ? housingAllowance : 0,
                        K9 = float.TryParse(employeeCompensation?.K_9, out float k9) ? k9 : 0,
                        TransportationAllowance = float.TryParse(employeeCompensation?.TransportationAllowance, out float transportationAllowance) ? transportationAllowance : 0,
                        TotalSalary = float.TryParse(employeeCompensation?.TotalSalary, out float totalSalary) ? totalSalary : 0,
                    };

                    var employeeSeizureScores = (await _emsScoreCriteriaEmployeeConfigurationRepository.FindAllAsync(s => s.EmployeeCode == candidate.EmployeeId && s.ValidDate >= DateTime.Now,
                            include: src => src.Include(s => s.EMSScoreCriteriaConfiguration)))
                            ?.Select(s => s.EMSScoreCriteriaConfiguration.Score);

                    rotationRequest.EMSRotationCandidates.Add(new EMSRotationCandidate
                    {
                        Id = rotationCandidateId,
                        EMSRotationRequestId = rotationRequest.Id,
                        RequestOrder = request.RequestOrder,
                        EmployeeId = candidate.EmployeeId,
                        EmployeeNameAr = employeeOriginalData.NameAr,
                        EmployeeNameEn = employeeOriginalData.NameEn,
                        PositionCode = candidate.PositionCode,
                        PositionTitleAr = jobOriginalData.PositionNameAr,
                        PositionTitleEn = jobOriginalData.PositionNameEn,
                        ManagerId = jobOriginalData.ManagerId,
                        ManagerNameAr = jobOriginalData.ManagerNameAr,
                        ManagerNameEn = jobOriginalData.ManagerNameEn,
                        JobCode = jobOriginalData.JobCode,
                        JobTitleAr = jobOriginalData.JobTitleAr,
                        JobTitleEn = jobOriginalData.JobTitleEn,
                        LocationId = employeeOriginalData.LocationId,
                        LocationAr = employeeOriginalData.LocationAr,
                        LocationEn = employeeOriginalData.LocationEn,
                        SectorId = employeeOriginalData.SectorId,
                        SectorAr = employeeOriginalData.SectorAr,
                        SectorEn = employeeOriginalData.SectorEn,
                        GeneralDepartmentId = employeeOriginalData.GeneralDepartmentId,
                        GeneralDepartmentAr = employeeOriginalData.GeneralDepartmentAr,
                        GeneralDepartmentEn = employeeOriginalData.GeneralDepartmentEn,
                        DepartmentId = employeeOriginalData.DepartmentId,
                        DepartmentAr = employeeOriginalData.DepartmentAr,
                        DepartmentEn = employeeOriginalData.DepartmentEn,
                        DevisionId = employeeOriginalData.DepartmentId,
                        DevisionAr = employeeOriginalData.DepartmentAr,
                        DevisionEn = employeeOriginalData.DepartmentEn,
                        SectionId = employeeOriginalData.SectionId,
                        SectionAr = employeeOriginalData.SectionAr,
                        SectionEn = employeeOriginalData.SectionEn,
                        UnitId = employeeOriginalData.UnitId,
                        UnitAr = employeeOriginalData.UnitAr,
                        UnitEn = employeeOriginalData.UnitEn,
                        Grade = employeeOriginalData.GradeEn,
                        CategoryAr = employeeOriginalData.CategoryAr,
                        CategoryEn = employeeOriginalData.CategoryEn,
                        CurrentCompensationData = currentCompensationData.ToJson(),
                        CurrentTotalSalary = currentCompensationData.TotalSalary,
                        SeizureScore = employeeSeizureScores.Any() ? (float?)employeeSeizureScores.Sum() : null,
                        HRBPFocalPoint = hrbpFocalPoint,
                        CompensationFocalPoint = compensationFocalPoint,
                        EMSRotationCandidateDestination = new EMSRotationCandidateDestination
                        {
                            Id = rotationCandidateId,
                            EMSRotationCandidateId = rotationCandidateId,
                            RequestOrder = request.RequestOrder,
                            EmployeeId = candidateDestination.EmployeeId,
                            EmployeeNameAr = employeeOriginalData.NameAr,
                            EmployeeNameEn = employeeOriginalData.NameEn,
                            PositionCode = candidateDestination.PositionCode,
                            PositionTitleAr = jobDestinationData.PositionNameAr,
                            PositionTitleEn = jobDestinationData.PositionNameEn,
                            ManagerId = jobDestinationData.ManagerId,
                            ManagerNameAr = jobDestinationData.ManagerNameAr,
                            ManagerNameEn = jobDestinationData.ManagerNameEn,
                            JobCode = jobDestinationData.JobCode,
                            JobTitleAr = jobDestinationData.JobTitleAr,
                            JobTitleEn = jobDestinationData.JobTitleEn,
                            LocationId = jobDestinationData.LocationId,
                            LocationAr = jobDestinationData.LocationAr,
                            LocationEn = jobDestinationData.LocationEn,
                            SectorId = jobDestinationData.SectorId,
                            SectorAr = jobDestinationData.SectorAr,
                            SectorEn = jobDestinationData.SectorEn,
                            GeneralDepartmentId = jobDestinationData.GeneralDepartmentId,
                            GeneralDepartmentAr = jobDestinationData.GeneralDepartmentAr,
                            GeneralDepartmentEn = jobDestinationData.GeneralDepartmentEn,
                            DepartmentId = jobDestinationData.DepartmentId,
                            DepartmentAr = jobDestinationData.DepartmentAr,
                            DepartmentEn = jobDestinationData.DepartmentEn,
                            DevisionId = jobDestinationData.DepartmentId,
                            DevisionAr = jobDestinationData.DepartmentAr,
                            DevisionEn = jobDestinationData.DepartmentEn,
                            SectionId = jobDestinationData.SectionId,
                            SectionAr = jobDestinationData.SectionAr,
                            SectionEn = jobDestinationData.SectionEn,
                            UnitId = jobDestinationData.UnitId,
                            UnitAr = jobDestinationData.UnitAr,
                            UnitEn = jobDestinationData.UnitEn,
                            Grade = jobDestinationData.GradeEn,
                            HRBPData = hrData.ToJson(),
                        },
                    });
                }

                if (isNewRotationRequst)
                {
                    rotationRequest.Errors = errors.ToJson();
                    rotationRequest.CreatedDate = DateTime.UtcNow;
                    await _emsRotationRequestRepository.AddAsync(rotationRequest);
                }
                else
                {
                    rotationRequest.ModifiedDate = DateTime.UtcNow;
                    await _emsRotationRequestRepository.UpdateAsync(rotationRequest);
                }

                var affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                    throw new YouxelException("Error Adding Rotation Request");

                return true;
            }
            catch (Exception ex)
            {
                throw new YouxelException(ex.Message);
            }
        }

        public async Task<GetRotationRequestFocalPointsDto> GetRotationRequestFocalPoints(string requestOrder)
        {
            var rotationCandidates = await _emsRotationCandidateRepository.GetAllAsync(c => c.RequestOrder == requestOrder);
            if (rotationCandidates == null || !rotationCandidates.Any())
                throw new YouxelException("Rotation Candidates Not Found!");

            var rotationRequestFocalPoints = new GetRotationRequestFocalPointsDto
            {
                HRBPFocalPoints = rotationCandidates.DistinctBy(c => c.HRBPFocalPoint).Select(c => c.HRBPFocalPoint).ToList(),
                CompensationFocalPoints = rotationCandidates.DistinctBy(c => c.CompensationFocalPoint).Select(c => c.CompensationFocalPoint).ToList(),
            };

            return rotationRequestFocalPoints;
        }

        #region Helper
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

        private (List<GetRotationPlanCandidateDto>, List<GetRotationPlanCandidateDto>) ConvertExcelToRotationPlanCandidates(ExcelPackage packagefile)
        {
            var rotationPlanCandidateOriginals = new List<GetRotationPlanCandidateDto>();
            var rotationPlanCandidateDestinations = new List<GetRotationPlanCandidateDto>();

            using (var package = packagefile)
            {
                var originalWorksheet = package.Workbook.Worksheets["original"]; // Assuming the data is in the first worksheet

                int originalRowCount = originalWorksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= originalRowCount; row++) // Assuming the first row is the header
                {
                    rotationPlanCandidateOriginals.Add(new GetRotationPlanCandidateDto
                    {
                        // Assuming the data is in columns A, B, and C
                        EmployeeId = originalWorksheet.Cells[row, 1].Value?.ToString(),
                        PositionCode = originalWorksheet.Cells[row, 2].Value?.ToString()
                    });
                }

                var destinationWorksheet = package.Workbook.Worksheets["destination"]; // Assuming the data is in the first worksheet

                int destinationRowCount = destinationWorksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= destinationRowCount; row++) // Assuming the first row is the header
                {
                    rotationPlanCandidateDestinations.Add(new GetRotationPlanCandidateDto
                    {
                        // Assuming the data is in columns A, B, and C
                        EmployeeId = destinationWorksheet.Cells[row, 1].Value?.ToString(),
                        PositionCode = destinationWorksheet.Cells[row, 2].Value?.ToString()
                    });
                }
            }

            return (rotationPlanCandidateOriginals, rotationPlanCandidateDestinations);
        }

        #endregion
    }
}
