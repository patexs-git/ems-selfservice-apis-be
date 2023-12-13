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
                bool hasPlanPreparation = false;
                var planPreparation = await _emsRotationPlanPreparationRepository.FirstOrDefaultAsync(c => c.FileName == fileNameWithExtension);
                if (planPreparation != null)
                    hasPlanPreparation = true;

                //string fileName = fileNameWithExtension.Substring(0, fileNameWithExtension.LastIndexOf("."));
                //var isGuid = Guid.TryParse(fileName, out Guid planPreparationId);
                //var planPreparation = new EMSRotationPlanPreparation();

                var rotationPlanPreparation = new RotationPlanPreparationDto();
                var swappingPlanPreparation = new SwappingPlanPreparationDto();
                var employeeSelectedInSwapping = new EmployeeInfo();

                if (hasPlanPreparation)
                {
                    //planPreparation = await _emsRotationPlanPreparationRepository.FindAsync(planPre.Id);
                    if (Enum.TryParse<PlanType>(planPreparation.RotationType, true, out PlanType planType))
                    {
                        //hasPlanPreparation = true;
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
                        RotationStatusId = Entities.Enum.RotationStatus.UnderProcessing,
                        CreatedByEmpId = request.CreatedByEmpId,
                        CreatedByEmpEmail = request.CreatedByEmail,
                        EffectiveDate = DateTime.ParseExact(effectiveDateStr, "dd/MM/yyyy", null),
                        Description = description,
                        EMSRotationPlanPreparationId = hasPlanPreparation ? planPreparation.Id : (Guid?)null,
                        RequestType = hasPlanPreparation ? planPreparation.RotationType : null,
                        NumberOfEmployees = rotationPlanPreparation.NumOfEmployees,
                        RotationPeriodType = hasPlanPreparation ? (planPreparation.RotationType == PlanType.Rotation.ToString() ? rotationPlanPreparation.RotationPeriod.ToString() : null) : null,
                        SectorId = hasPlanPreparation ? (rotationPlanPreparation.Sector?.Id ?? swappingPlanPreparation.Sector?.Id ?? employeeSelectedInSwapping?.SectorId) : null,
                        SectorEn = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameEn ?? swappingPlanPreparation.Sector?.NameEn ?? employeeSelectedInSwapping?.SectorEn) : null,
                        SectorAr = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameAr ?? swappingPlanPreparation.Sector?.NameAr ?? employeeSelectedInSwapping?.SectorAr) : null,
                        CreatedDate = DateTime.UtcNow,
                    };
                }
                else //update (delete old rotation candidates)
                {
                    isNewRotationRequst = false;

                    rotationRequest.Errors = null;
                    rotationRequest.RotationStatusId = Entities.Enum.RotationStatus.UnderProcessing;
                    rotationRequest.EffectiveDate = DateTime.ParseExact(effectiveDateStr, "dd/MM/yyyy", null);
                    rotationRequest.Description = description;
                    rotationRequest.EMSRotationPlanPreparationId = hasPlanPreparation ? planPreparation.Id : (Guid?)null;
                    rotationRequest.RequestType = hasPlanPreparation ? planPreparation.RotationType : null;
                    rotationRequest.NumberOfEmployees = rotationPlanPreparation.NumOfEmployees;
                    rotationRequest.RotationPeriodType = hasPlanPreparation ? (planPreparation.RotationType == PlanType.Rotation.ToString() ? rotationPlanPreparation.RotationPeriod.ToString() : null) : null;
                    rotationRequest.SectorId = hasPlanPreparation ? (rotationPlanPreparation.Sector?.Id ?? swappingPlanPreparation.Sector?.Id ?? employeeSelectedInSwapping?.SectorId) : null;
                    rotationRequest.SectorEn = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameEn ?? swappingPlanPreparation.Sector?.NameEn ?? employeeSelectedInSwapping?.SectorEn) : null;
                    rotationRequest.SectorAr = hasPlanPreparation ? (rotationPlanPreparation.Sector?.NameAr ?? swappingPlanPreparation.Sector?.NameAr ?? employeeSelectedInSwapping?.SectorAr) : null;
                    rotationRequest.ModifiedDate = DateTime.UtcNow;
                }

                if (isNewRotationRequst)
                    await _emsRotationRequestRepository.AddAsync(rotationRequest);
                else
                    await _emsRotationRequestRepository.UpdateAsync(rotationRequest);

                var affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                    throw new YouxelException("Error Adding Rotation Request");

                var errors = new List<string>();

                if ((rotationPlanCandidateOriginals.Count() != rotationPlanCandidateOriginals.DistinctBy(c => c.EmployeeId).Count()) ||
                    (rotationPlanCandidateDestinations.Count() != rotationPlanCandidateDestinations.DistinctBy(c => c.EmployeeId).Count()))
                    errors.Add("Duplicate Employees");

                if (!errors.Any())
                {
                    string firstEmployeeSectorId = null;
                    rotationRequest.EMSRotationCandidates = new List<EMSRotationCandidate>();
                    foreach (var candidate in rotationPlanCandidateOriginals)
                    {
                        if (string.IsNullOrWhiteSpace(candidate.EmployeeId) || string.IsNullOrWhiteSpace(candidate.PositionCode))
                            continue;

                        var candidateDestination = rotationPlanCandidateDestinations.FirstOrDefault(d => d.EmployeeId == candidate.EmployeeId);
                        if (candidateDestination == null || string.IsNullOrWhiteSpace(candidateDestination.PositionCode))
                            continue;

                        var employeeOriginalData = await _emsRepository.GetEmployeeInfoById(candidate.EmployeeId);
                        if (employeeOriginalData == null)
                        {
                            errors.Add($"Employee Info For {candidate.EmployeeId} Not Found!");
                            break;
                        }

                        var jobOriginalData = await _emsRepository.GetJobInfoByPositionId(candidate.PositionCode);
                        if (jobOriginalData == null)
                        {
                            errors.Add($"Original Position Info For {candidate.PositionCode} Not Found!");
                            break;
                        }

                        //var employeeDestinationData = await _emsRepository.GetEmployeeInfoById(candidateDestination.EmployeeId);
                        //if (employeeDestinationData == null) continue;

                        var jobDestinationData = await _emsRepository.GetJobInfoByPositionId(candidateDestination.PositionCode);
                        if (jobDestinationData == null)
                        {
                            errors.Add($"Destination Position Info For {candidateDestination.PositionCode} Not Found!");
                            break;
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
                            break;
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
                            break;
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

                        var employeeSeizureScores = (await _emsScoreCriteriaEmployeeConfigurationRepository.FindAllAsync(s => s.EmployeeCode == candidate.EmployeeId && s.ValidDate >= DateTime.Now,
                                include: src => src.Include(s => s.EMSScoreCriteriaConfiguration)))
                                ?.Select(s => s.EMSScoreCriteriaConfiguration.Score);
                        if (firstEmployeeSectorId == null)
                            firstEmployeeSectorId = employeeOriginalData.SectorId;

                        if (firstEmployeeSectorId != employeeOriginalData.SectorId)
                        {
                            errors.Add($"Employees didn't have same sector!");
                            break;
                        }
                        rotationRequest.EMSRotationCandidates.Add(new EMSRotationCandidate
                        {
                            Id = rotationCandidateId,
                            EMSRotationRequestId = rotationRequest.Id,
                            RequestOrder = request.RequestOrder,
                            EmployeeId = candidate.EmployeeId,
                            EmployeeNameAr = employeeOriginalData.NameAr,
                            EmployeeNameEn = employeeOriginalData.NameEn,
                            PositionCode = candidate.PositionCode,
                            PositionTitleAr = jobOriginalData.PositionNameAr ?? jobOriginalData.PositionNameEn,
                            PositionTitleEn = jobOriginalData.PositionNameEn ?? jobOriginalData.PositionNameAr,
                            ManagerId = jobOriginalData.ManagerId,
                            ManagerNameAr = jobOriginalData.ManagerNameAr,
                            ManagerNameEn = jobOriginalData.ManagerNameEn,
                            JobCode = jobOriginalData.JobCode,
                            JobTitleAr = jobOriginalData.JobTitleAr,
                            JobTitleEn = jobOriginalData.JobTitleEn,
                            LocationId = employeeOriginalData.LocationId,
                            LocationAr = employeeOriginalData.LocationAr ?? employeeOriginalData.LocationEn,
                            LocationEn = employeeOriginalData.LocationEn ?? employeeOriginalData.LocationAr,
                            SectorId = employeeOriginalData.SectorId,
                            SectorAr = employeeOriginalData.SectorAr ?? employeeOriginalData.SectorEn,
                            SectorEn = employeeOriginalData.SectorEn ?? employeeOriginalData.SectorAr,
                            GeneralDepartmentId = employeeOriginalData.GeneralDepartmentId,
                            GeneralDepartmentAr = employeeOriginalData.GeneralDepartmentAr ?? employeeOriginalData.GeneralDepartmentEn,
                            GeneralDepartmentEn = employeeOriginalData.GeneralDepartmentEn ?? employeeOriginalData.GeneralDepartmentAr,
                            DepartmentId = employeeOriginalData.DepartmentId,
                            DepartmentAr = employeeOriginalData.DepartmentAr ?? employeeOriginalData.DepartmentEn,
                            DepartmentEn = employeeOriginalData.DepartmentEn ?? employeeOriginalData.DepartmentAr,
                            DevisionId = employeeOriginalData.DivisionId,
                            DevisionAr = employeeOriginalData.DivisionAr ?? employeeOriginalData.DivisionEn,
                            DevisionEn = employeeOriginalData.DivisionEn ?? employeeOriginalData.DivisionAr,
                            SectionId = employeeOriginalData.SectionId,
                            SectionAr = employeeOriginalData.SectionAr ?? employeeOriginalData.SectionEn,
                            SectionEn = employeeOriginalData.SectionEn ?? employeeOriginalData.SectionAr,
                            UnitId = employeeOriginalData.UnitId,
                            UnitAr = employeeOriginalData.UnitAr ?? employeeOriginalData.UnitEn,
                            UnitEn = employeeOriginalData.UnitEn ?? employeeOriginalData.UnitAr,
                            Grade = employeeOriginalData.GradeEn,
                            CategoryAr = employeeOriginalData.CategoryAr,
                            CategoryEn = employeeOriginalData.CategoryEn,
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
                                PositionTitleAr = jobDestinationData.PositionNameAr ?? jobDestinationData.PositionNameEn,
                                PositionTitleEn = jobDestinationData.PositionNameEn ?? jobDestinationData.PositionNameAr,
                                ManagerId = jobDestinationData.ManagerId,
                                ManagerNameAr = jobDestinationData.ManagerNameAr,
                                ManagerNameEn = jobDestinationData.ManagerNameEn,
                                JobCode = jobDestinationData.JobCode,
                                JobTitleAr = jobDestinationData.JobTitleAr ?? jobDestinationData.JobTitleEn,
                                JobTitleEn = jobDestinationData.JobTitleEn ?? jobDestinationData.JobTitleAr,
                                LocationId = jobDestinationData.LocationId,
                                LocationAr = jobDestinationData.LocationAr ?? jobDestinationData.LocationEn,
                                LocationEn = jobDestinationData.LocationEn ?? jobDestinationData.LocationAr,
                                SectorId = jobDestinationData.SectorId,
                                SectorAr = jobDestinationData.SectorAr ?? jobDestinationData.SectorEn,
                                SectorEn = jobDestinationData.SectorEn ?? jobDestinationData.SectorAr,
                                GeneralDepartmentId = jobDestinationData.GeneralDepartmentId,
                                GeneralDepartmentAr = jobDestinationData.GeneralDepartmentAr ?? jobDestinationData.GeneralDepartmentEn,
                                GeneralDepartmentEn = jobDestinationData.GeneralDepartmentEn ?? jobDestinationData.GeneralDepartmentAr,
                                DepartmentId = jobDestinationData.DepartmentId,
                                DepartmentAr = jobDestinationData.DepartmentAr ?? jobDestinationData.DepartmentEn,
                                DepartmentEn = jobDestinationData.DepartmentEn ?? jobDestinationData.DepartmentAr,
                                DevisionId = jobDestinationData.DivisionId,
                                DevisionAr = jobDestinationData.DivisionAr ?? jobDestinationData.DivisionEn,
                                DevisionEn = jobDestinationData.DivisionEn ?? jobDestinationData.DivisionAr,
                                SectionId = jobDestinationData.SectionId,
                                SectionAr = jobDestinationData.SectionAr ?? jobDestinationData.SectionEn,
                                SectionEn = jobDestinationData.SectionEn ?? jobDestinationData.SectionAr,
                                UnitId = jobDestinationData.UnitId,
                                UnitAr = jobDestinationData.UnitAr ?? jobDestinationData.UnitEn,
                                UnitEn = jobDestinationData.UnitEn ?? jobDestinationData.UnitAr,
                                Grade = jobDestinationData.GradeEn,
                                HRBPData = hrData.ToJson(),
                                CostCenterId = jobDestinationData.CostCenterId,
                                ManagerPositionCode = jobDestinationData.ManagerPositionId,
                                ManagerPositionNameAr = jobDestinationData.ManagerPositionNameAr,
                                ManagerPositionNameEn = jobDestinationData.ManagerPositionNameEn,
                            },
                        });
                    }
                }

                if (errors.Any())
                {
                    rotationRequest.Errors = errors.ToJson();
                    rotationRequest.EMSRotationCandidates = null;
                    rotationRequest.RotationStatusId = Entities.Enum.RotationStatus.Failed;
                }
                else
                    rotationRequest.RotationStatusId = Entities.Enum.RotationStatus.Compeleted;

                if (isNewRotationRequst)
                    rotationRequest.CreatedDate = DateTime.UtcNow;
                else
                    rotationRequest.ModifiedDate = DateTime.UtcNow;

                await _emsRotationRequestRepository.UpdateAsync(rotationRequest);

                affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                    throw new YouxelException("Error Updating Rotation Request");

                if (errors.Any())
                    return false;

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
            //if (rotationCandidates == null || !rotationCandidates.Any())
            //    throw new YouxelException("Rotation Candidates Not Found!");

            if (rotationCandidates == null || !rotationCandidates.Any())
                return new GetRotationRequestFocalPointsDto
                {
                    HRBPFocalPoints = new List<string>(),
                    CompensationFocalPoints = new List<string>()
                };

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
                    var employeeId = originalWorksheet.Cells[row, 1].Value?.ToString().Trim();
                    var positionCode = originalWorksheet.Cells[row, 2].Value?.ToString().Trim();
                    if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(positionCode))
                        continue;

                    rotationPlanCandidateOriginals.Add(new GetRotationPlanCandidateDto
                    {
                        // Assuming the data is in columns A, B, and C
                        EmployeeId = employeeId,
                        PositionCode = positionCode
                    });
                }

                var destinationWorksheet = package.Workbook.Worksheets["destination"]; // Assuming the data is in the first worksheet

                int destinationRowCount = destinationWorksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= destinationRowCount; row++) // Assuming the first row is the header
                {
                    var employeeId = destinationWorksheet.Cells[row, 1].Value?.ToString().Trim();
                    var positionCode = destinationWorksheet.Cells[row, 2].Value?.ToString().Trim();
                    if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(positionCode))
                        continue;

                    rotationPlanCandidateDestinations.Add(new GetRotationPlanCandidateDto
                    {
                        // Assuming the data is in columns A, B, and C
                        EmployeeId = employeeId,
                        PositionCode = positionCode
                    });
                }
            }

            return (rotationPlanCandidateOriginals, rotationPlanCandidateDestinations);
        }

        #endregion
    }
}
