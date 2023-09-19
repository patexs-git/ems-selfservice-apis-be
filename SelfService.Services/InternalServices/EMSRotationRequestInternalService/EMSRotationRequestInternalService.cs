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
        private readonly IRequestRepository _requestRepository;
        private readonly ISpecialCircuTransferRequestInternalServices _specialCircuTransferRequestInternalServices;
        private readonly IUnitOfWork _unitOfWork;

        public EMSRotationRequestInternalService(IFileRepository fileRepository, IEMSRotationPlanPreparationRepository emsRotationPlanPreparationRepository,
            IEMSRotationRequestRepository emsRotationRequestRepository, IEMSRotationCandidateRepository emsRotationCandidateRepository,
            IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository, IEMSRepository emsRepository, IRequestRepository requestRepository,
            ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices, IUnitOfWork unitOfWork)
        {
            _fileRepository = fileRepository;
            _emsRotationPlanPreparationRepository = emsRotationPlanPreparationRepository;
            _emsRotationRequestRepository = emsRotationRequestRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _emsRepository = emsRepository;
            _requestRepository = requestRepository;
            _specialCircuTransferRequestInternalServices = specialCircuTransferRequestInternalServices;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> AddRotationRequest(Guid requestId)
        {
            try
            {
                var request = await _requestRepository.FindAsync(requestId);
                if (request == null)
                    throw new YouxelException("Request Not Found!");
                var payload = JsonConvert.DeserializeObject<InitiateRequestDto[]>(request.SubmittedRowDataJson);
                var newPayload = payload.FirstOrDefault(p => p.name.ToLower().StartsWith("new"));

                var fileId = newPayload.value[0]["attachments"].value[0]["fileId"];
                var fileNameWithExtension = newPayload.value[0]["attachments"].value[0]["fileName"];
                var file = await _fileRepository.GetBase64ByFileId(fileId);
                string data = file.data;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                ExcelPackage package = ConvertBase64ToExcelPackage(data);
                var rotationPlanCandidateOriginals = ConvertExcelToRotationPlanCandidates(package, "original");
                var rotationPlanCandidateDestinations = ConvertExcelToRotationPlanCandidates(package, "destination");

                // workaround to relate rotation request with plan preparation
                Guid? fileName = fileNameWithExtension.Substring(0, fileNameWithExtension.LastIndexOf("."));
                var planPreparation = new EMSRotationPlanPreparation();
                var rotationPlanPreparation = new RotationPlanPreparationDto();
                var swappingPlanPreparation = new SwappingPlanPreparationDto();
                if (fileName != null)
                {
                    planPreparation = await _emsRotationPlanPreparationRepository.FindAsync(fileName);
                    if (planPreparation != null && Enum.TryParse<PlanType>(planPreparation.RotationType, true, out PlanType planType))
                    {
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
                }

                var employeeSelectedInSwapping = new EmployeeInfo();
                if (rotationPlanPreparation.Sector?.Id == null)
                {
                    employeeSelectedInSwapping = await _emsRepository.GetEmployeeInfoById(swappingPlanPreparation.EmployeeId);
                }

                var rotationRequest = new EMSRotationRequest
                {
                    Id = Guid.NewGuid(),
                    RequestId = requestId,
                    RequestOrder = request.RequestOrder,
                    CreatedByEmpId = request.CreatedByEmpId,
                    CreatedByEmpEmail = request.CreatedByEmail,
                    EffectiveDate = newPayload.value[0]["effectiveDate"],
                    Description = newPayload.value[0]["description"],
                    EMSRotationPlanPreparationId = planPreparation.Id,
                    RequestType = planPreparation.RotationType,
                    NumberOfEmployees = (ulong)rotationPlanPreparation.NumOfEmployees,
                    RotationPeriodType = swappingPlanPreparation != null ? rotationPlanPreparation.RotationPeriod.ToString() : null,
                    SectorId = rotationPlanPreparation.Sector?.Id ?? swappingPlanPreparation.Sector?.Id ?? employeeSelectedInSwapping?.SectorId,
                    SectorEn = rotationPlanPreparation.Sector?.NameEn ?? swappingPlanPreparation.Sector?.NameEn ?? employeeSelectedInSwapping?.SectorEn,
                    SectorAr = rotationPlanPreparation.Sector?.NameAr ?? swappingPlanPreparation.Sector?.NameAr ?? employeeSelectedInSwapping?.SectorAr,
                    EMSRotationCandidates = new List<EMSRotationCandidate>(),
                };

                foreach (var candidate in rotationPlanCandidateOriginals)
                {
                    var candidateDestination = rotationPlanCandidateDestinations.FirstOrDefault(d => d.EmployeeId == candidate.EmployeeId);
                    if (candidateDestination == null)
                        continue;

                    var employeeOriginalData = await _emsRepository.GetEmployeeInfoById(candidate.EmployeeId);
                    if (employeeOriginalData == null) continue;

                    var jobOriginalData = await _emsRepository.GetJobInfoByPositionId(candidate.PositionCode);
                    if (jobOriginalData == null) continue;

                    //var employeeDestinationData = await _emsRepository.GetEmployeeInfoById(candidateDestination.EmployeeId);
                    //if (employeeDestinationData == null) continue;

                    var jobDestinationData = await _emsRepository.GetJobInfoByPositionId(candidateDestination.PositionCode);
                    if (jobDestinationData == null) continue;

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
                        throw new YouxelException($"HRBP Focal Point For Employee {candidate.EmployeeId} Not Found!");

                    var compensationFocalPoint = (await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto
                    {
                        SectorId = employeeOriginalData.SectorId,
                        GeneralDepId = employeeOriginalData.GeneralDepartmentId,
                        DepartmentId = employeeOriginalData.DepartmentId,
                        DivisionId = employeeOriginalData.DivisionId,
                        JobTitelId = PendingOn.EMSCompensation,
                    }))?.FocalPoint?.Id;
                    if (string.IsNullOrWhiteSpace(compensationFocalPoint))
                        throw new YouxelException($"Compensation Focal Point For Employee {candidate.EmployeeId} Not Found!");

                    var hrData = new HRFutureInfoDto
                    {
                        EmployeeId = candidate.EmployeeId,
                        EffectiveDate = rotationRequest.EffectiveDate,
                        LocationId = jobDestinationData.LocationId,
                        LocationAr = jobDestinationData.LocationAr,
                        LocationEn = jobDestinationData.LocationEn,
                        FutureManagerId = jobDestinationData.ManagerId
                    };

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
                        HRBPFocalPoint = hrbpFocalPoint,
                        CompensationFocalPoint = compensationFocalPoint,
                        EMSRotationCandidateDestination = new EMSRotationCandidateDestination
                        {
                            Id = rotationCandidateId,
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

                await _emsRotationRequestRepository.AddAsync(rotationRequest);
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
                CompensationFocalPoints = rotationCandidates.DistinctBy(c => c.HRBPFocalPoint).Select(c => c.CompensationFocalPoint).ToList(),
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

        private List<GetRotationPlanCandidateDto> ConvertExcelToRotationPlanCandidates(ExcelPackage packagefile, string workSheetName)
        {
            var rotationPlanCandidates = new List<GetRotationPlanCandidateDto>();

            using (var package = packagefile)
            {
                var worksheet = package.Workbook.Worksheets[workSheetName]; // Assuming the data is in the first worksheet

                int rowCount = worksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= rowCount; row++) // Assuming the first row is the header
                {
                    rotationPlanCandidates.Add(new GetRotationPlanCandidateDto
                    {
                        // Assuming the data is in columns A, B, and C
                        EmployeeId = worksheet.Cells[row, 1].Value?.ToString(),
                        PositionCode = worksheet.Cells[row, 2].Value?.ToString()
                    });
                }
            }

            return rotationPlanCandidates;
        }

        #endregion
    }
}
