using AutoMapper;
using Microsoft.AspNetCore.Http;
using MoreLinq;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeeExemption;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EmployeeExemptionService.Dto;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.Services.EmployeeExemptionService
{
    public class EmployeeExemptionService : ServiceResponse, IEmployeeExemptionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _userName;
        private readonly IEmployeeExemptionRepository _employeeExemptionRepository;
        private readonly IEMSRotationCandidateDestinationRepository _emsRotationCandidateDestinationRepository;
        private readonly IFireForgetRepositoryHandler _fireForgetRepositoryHandler;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeExemptionService(IHttpContextAccessor httpContextAccessor, IEmployeeExemptionRepository employeeExemptionRepository, IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository,
            IFireForgetRepositoryHandler fireForgetRepositoryHandler, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _httpContextAccessor = httpContextAccessor;
            _userName = _httpContextAccessor.HttpContext.User.FindFirstValue("user");
            _employeeExemptionRepository = employeeExemptionRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _fireForgetRepositoryHandler = fireForgetRepositoryHandler;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public ServiceOutput UploadFile(IFormFile file)
        {
            var employeeIds = new List<string>();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(file.OpenReadStream()))
            {
                ExcelWorksheet worksheetTransportation = package.Workbook.Worksheets["Employee Exemptions"];
                int rowCount = worksheetTransportation.Dimension.End.Row;
                for (int row = 2; row <= rowCount; row++)
                {
                    var employeeId = worksheetTransportation.Cells[row, 1].Value.ToString().Trim();
                    if (string.IsNullOrEmpty(employeeId))
                        continue;
                    employeeIds.Add(employeeId);
                }
            }

            if (!employeeIds.Any())
                return GetResponse(false);

            AddEmployeeExemptionsHandler(employeeIds);

            return GetResponse(true);
        }

        public async Task<ServiceOutput> GetAllAsync(EmployeeExemptionFilter filter)
        {
            var (totalCount, employeeExemptions) = await _employeeExemptionRepository.GetEmployeeExemptionsPaged(filter);
            if (!employeeExemptions.Any())
                return GetResponse(null);

            var data = _mapper.Map<List<GetEmployeeExemptionDto>>(employeeExemptions);
            return GetPaginatedResponse(data, totalCount, totalCount / filter.Take);
        }

        public async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var employeeExemption = await _employeeExemptionRepository.FindAsync(id);
            if (employeeExemption == null)
                throw new EntityNotFoundException();

            var data = _mapper.Map<GetEmployeeExemptionDetailsDto>(employeeExemption);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> DeleteByIdAsync(Guid id)
        {
            var employeeExemption = await _employeeExemptionRepository.GetAsync(e => e.Id == id);
            if (employeeExemption == null)
                throw new EntityNotFoundException();

            employeeExemption.IsDeleted = true;
            employeeExemption.ModifiedDate = DateTime.Now;
            employeeExemption.ModifiedById = _userName;
            await _employeeExemptionRepository.UpdateAsync(employeeExemption);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                return GetResponse(false, "ERR_EMS_54");

            return GetResponse(true, "SUCCESS_15", true);
        }

        public async Task<ServiceOutput> AddEmployeeExemptions(List<string> employeeIds, string requestOrder)
        {
            var rotationCandidateDestination = await _emsRotationCandidateDestinationRepository.GetAllAsync(r => r.RequestOrder == requestOrder && employeeIds.Contains(r.EmployeeId));
            if (rotationCandidateDestination == null || !rotationCandidateDestination.Any())
                throw new EntityNotFoundException();

            rotationCandidateDestination.ForEach(d => d.IsExempt = true);
            _emsRotationCandidateDestinationRepository.UpdateRange(rotationCandidateDestination);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Updating Rotation Candidate Destinations Exemption");

            AddEmployeeExemptionsHandler(employeeIds);

            return GetResponse(true);
        }

        public async Task<ServiceOutput> ExportEmployeeExemptions(ExportEmployeeExemptionsFilter filter)
        {
            var employeeExemptions = await _employeeExemptionRepository.GetAllEmployeeExemptions(filter);
            if (!employeeExemptions.Any())
                return GetResponse(null);

            var data = _mapper.Map<List<GetEmployeeExemptionDetailsDto>>(employeeExemptions);
            return GetResponse(data);
        }

        #region Helper
        private void AddEmployeeExemptionsHandler(List<string> employeeIds)
        {
            _fireForgetRepositoryHandler.ExecuteAddingEmployeeExemptions(async (employeeExemptionRepository, emsRepositiry, unitOfWork) =>
            {
                var employeeExemptions = await employeeExemptionRepository.GetAllAsync(e => employeeIds.Contains(e.EmployeeId));
                var newEmployeeExemptions = new List<EmployeeExemption>();
                var employeeExemptionIds = employeeExemptions.Select(e => e.EmployeeId);
                var invalidEmployeeIds = new List<string>();
                foreach (var employeeId in employeeIds)
                {
                    var employeeInfo = await emsRepositiry.GetEmployeeInfoById(employeeId);
                    if (employeeInfo == null)
                    {
                        invalidEmployeeIds.Add(employeeId);
                        continue;
                    }
                    var jobOriginalData = await emsRepositiry.GetJobInfoByPositionId(employeeInfo.PositionId);

                    if (employeeExemptionIds.Contains(employeeId))//update
                    {
                        var employeeExemption = employeeExemptions.FirstOrDefault(e => e.EmployeeId == employeeId);
                        employeeExemption.ExemptionEndDate = DateTime.Now.AddYears(1);
                        employeeExemption.IsDeleted = false;

                        employeeExemption.EmployeeNameAr = employeeInfo.NameAr;
                        employeeExemption.EmployeeNameEn = employeeInfo.NameEn;
                        employeeExemption.JobCode = jobOriginalData?.JobCode;
                        employeeExemption.JobTitleAr = employeeInfo.JobTitleAr;
                        employeeExemption.JobTitleEn = employeeInfo.JobTitleEn;
                        employeeExemption.LocationId = employeeInfo.LocationId;
                        employeeExemption.LocationAr = employeeInfo.LocationAr;
                        employeeExemption.LocationEn = employeeInfo.LocationEn;
                        employeeExemption.SectorId = employeeInfo.SectorId;
                        employeeExemption.SectorAr = employeeInfo.SectorAr;
                        employeeExemption.SectorEn = employeeInfo.SectorEn;
                        employeeExemption.GeneralDepartmentId = employeeInfo.GeneralDepartmentId;
                        employeeExemption.GeneralDepartmentAr = employeeInfo.GeneralDepartmentAr;
                        employeeExemption.GeneralDepartmentEn = employeeInfo.GeneralDepartmentEn;
                        employeeExemption.DepartmentId = employeeInfo.DepartmentId;
                        employeeExemption.DepartmentAr = employeeInfo.DepartmentAr;
                        employeeExemption.DepartmentEn = employeeInfo.DepartmentEn;
                        employeeExemption.DivisionId = employeeInfo.DivisionId;
                        employeeExemption.DivisionAr = employeeInfo.DivisionAr;
                        employeeExemption.DivisionEn = employeeInfo.DivisionEn;
                        employeeExemption.SectionId = employeeInfo.SectionId;
                        employeeExemption.SectionAr = employeeInfo.SectionAr;
                        employeeExemption.SectionEn = employeeInfo.SectionEn;
                        employeeExemption.UnitId = employeeInfo.UnitId;
                        employeeExemption.UnitAr = employeeInfo.UnitAr;
                        employeeExemption.UnitEn = employeeInfo.UnitEn;
                        employeeExemption.ModifiedDate = DateTime.Now;
                        employeeExemption.ModifiedById = _userName;
                    }
                    else //add
                    {
                        newEmployeeExemptions.Add(new EmployeeExemption
                        {
                            EmployeeId = employeeId,
                            ExemptionEndDate = DateTime.Now.AddYears(1),
                            EmployeeNameAr = employeeInfo.NameAr,
                            EmployeeNameEn = employeeInfo.NameEn,
                            JobCode = jobOriginalData?.JobCode,
                            JobTitleAr = employeeInfo.JobTitleAr,
                            JobTitleEn = employeeInfo.JobTitleEn,
                            LocationId = employeeInfo.LocationId,
                            LocationAr = employeeInfo.LocationAr,
                            LocationEn = employeeInfo.LocationEn,
                            SectorId = employeeInfo.SectorId,
                            SectorAr = employeeInfo.SectorAr,
                            SectorEn = employeeInfo.SectorEn,
                            GeneralDepartmentId = employeeInfo.GeneralDepartmentId,
                            GeneralDepartmentAr = employeeInfo.GeneralDepartmentAr,
                            GeneralDepartmentEn = employeeInfo.GeneralDepartmentEn,
                            DepartmentId = employeeInfo.DepartmentId,
                            DepartmentAr = employeeInfo.DepartmentAr,
                            DepartmentEn = employeeInfo.DepartmentEn,
                            DivisionId = employeeInfo.DivisionId,
                            DivisionAr = employeeInfo.DivisionAr,
                            DivisionEn = employeeInfo.DivisionEn,
                            SectionId = employeeInfo.SectionId,
                            SectionAr = employeeInfo.SectionAr,
                            SectionEn = employeeInfo.SectionEn,
                            UnitId = employeeInfo.UnitId,
                            UnitAr = employeeInfo.UnitAr,
                            UnitEn = employeeInfo.UnitEn,
                            CreatedDate = DateTime.Now,
                            CreatedById = _userName,
                        });
                    }
                }
                employeeExemptionRepository.UpdateRange(employeeExemptions);
                await employeeExemptionRepository.AddRangeAsync(newEmployeeExemptions);
                await unitOfWork.CommitAsync();
            });

        }
        #endregion
    }
}
