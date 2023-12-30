using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.Services.MobilityEngineConfigurationService.DTO;
using SelfService.Services.Services.ScoringEngineConfig.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Entities;

namespace SelfService.Services.Services.MobilityEngineConfigurationService
{
    public class MobilityEngineConfigurationService : CrudService<EMSMobilityEngineConfiguration, MobilityEngineConfigRequest, MobilityEngineConfigResponse>, IMobilityEngineConfigurationService
    {
        private readonly IMobilityEngineConfigurationRepository mobilityEngineConfigurationRepository;
        private readonly IFileRepository _fileRepository;
        private readonly IConfiguration _configuration;
        private readonly string _fileDownload;
        private readonly IEMSMobilityEngineViolationsRepository _violationsRepo;
        public MobilityEngineConfigurationService(IMobilityEngineConfigurationRepository mobilityEngineConfigurationRepository,
            IServiceBaseParameter<EMSMobilityEngineConfiguration, Guid?> paramerters, IFileRepository fileRepository,
            IEMSMobilityEngineViolationsRepository violationsRepo, IConfiguration configuration)
            : base(paramerters)
        {
            _configuration = configuration;
            this.mobilityEngineConfigurationRepository = mobilityEngineConfigurationRepository;
            _fileDownload = _configuration["MicroServicesBaseUrls:FileManagerService"] + _configuration["FileManager:FileStorage"];
            _fileRepository = fileRepository;
            _violationsRepo = violationsRepo;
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
                    //DummyDemographics = oldEntity.DummyDemographics,
                    EmpExemptedFromRotation = oldEntity.EmpExemptedFromRotation,
                    EmployeeCurrentPort = oldEntity.EmployeeCurrentPort,
                    EmpPreferredPort = oldEntity.EmpPreferredPort,
                    //LimitNoOfEmployeesPerDepartment = oldEntity.LimitNoOfEmployeesPerDepartment,
                    //PortCPriority = oldEntity.PortCPriority,
                    Grade = oldEntity.Grade,
                    LimitOnNoOfSwapsPerEmp = oldEntity.LimitOnNoOfSwapsPerEmp,
                    MaxNoOfSwapsPerEmp = oldEntity.MaxNoOfSwapsPerEmp,
                    PositionTitle = oldEntity.PositionTitle,
                    PreviousEmpViolationAtDestinationPort = oldEntity.PreviousEmpViolationAtDestinationPort,
                    EMSMobEngineConfigDetail = oldEntity.EMSMobEngineConfigDetail,
                    AllowedDiffInGrade = oldEntity.AllowedDiffInGrade,  
                    MinGrade = oldEntity.MinGrade,
                    ExemptionPeriod = oldEntity.ExemptionPeriod,
                    DaysBeforeRotationEnd = oldEntity.DaysBeforeRotationEnd,
                    MaxPerDept = oldEntity.MaxPerDept
                };
                model.SheetId = oldEntity.SheetId;
                model.SheetName = oldEntity.SheetName;
                model.SheetUrl = oldEntity.SheetUrl;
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

        public async Task<ServiceOutput> SaveMobilityEngineConfigurationSheet(IFormFile File)
        {
            try
            {
                var fileList = new List<IFormFile>();
                fileList.Add(File);
                var UploadFile = await _fileRepository.UploadFileEMS(fileList);
                if (UploadFile.Result == null)
                {
                    return GetResponse(null, "ERR_EMS_Internal_55", false);
                }

                var oldEntity = mobilityEngineConfigurationRepository.GetAll(x => x.IsDeleted == false).FirstOrDefault();
                

                using (ExcelPackage package = new ExcelPackage(File.OpenReadStream()))
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    ExcelWorksheet workSheet = package.Workbook.Worksheets["Sheet1"];
                    int colCount = workSheet.Dimension.End.Column;
                    int rowCount = workSheet.Dimension.End.Row;
                    List<EMSMobilityEngineViolations> violationsList = new List<EMSMobilityEngineViolations>();
                    if(rowCount < 2)
                        return GetResponse(null, "ERR_INT_53", false);
                    for (int row = 2; row <= rowCount; row++)
                    {
                        //DateTime ViolationDate = DateTime.Parse(workSheet.Cells[row, 2].Value.ToString());
                        //DateTime ViolationDate = DateTime.FromOADate(double.Parse(workSheet.Cells[row, 2].Value.ToString()));
                        //DateTime ViolationDate;
                        //if (DateTime.TryParse(workSheet.Cells[row, 2].Value.ToString(), out ViolationDate))
                        //{
                        //    EMSMobilityEngineViolations item = new EMSMobilityEngineViolations();
                        //    item.EmployeeCode = workSheet.Cells[row, 1].Value.ToString().Trim();
                        //    item.ViolationDate = ViolationDate;
                        //    item.Port = workSheet.Cells[row, 3].Value.ToString().Trim();
                        //    //item.MobilityEngineConfigurationId = oldEntity.Id;
                        //    violationsList.Add(item);
                        //}

                        var item = new EMSMobilityEngineViolations()
                        {
                            EmployeeCode = workSheet.Cells[row, 1].Value.ToString().Trim(),
                            ViolationType = workSheet.Cells[row, 2].Value.ToString().Trim(),
                            Port = workSheet.Cells[row, 3].Value.ToString().Trim(),
                        };
                        
                        if (string.IsNullOrEmpty(item.EmployeeCode) && string.IsNullOrEmpty(item.ViolationType) && string.IsNullOrEmpty(item.Port))
                            continue;

                        if (string.IsNullOrEmpty(item.EmployeeCode) || string.IsNullOrEmpty(item.ViolationType) || string.IsNullOrEmpty(item.Port))
                            return GetResponse(null, "ERR_INT_53", false);

                        violationsList.Add(item);
                    }
                    DeleteOldData(oldEntity.Id);
                    _violationsRepo.AddRange(violationsList);
                    
                    if (oldEntity != null)
                    {
                        var entity = Mapper.Map<EMSMobilityEngineConfiguration, MobilityEngineConfigRequest>(oldEntity);
                        entity.IsDeleted = true;
                        await UpdateAsync(entity);
                        
                        entity.ModifiedDate = DateTime.Now;
                        entity.SheetId = UploadFile.Result[0].Id;
                        entity.SheetName = UploadFile.Result[0].Name;
                        entity.SheetUrl = _fileDownload + "/" + UploadFile.Result[0].Id;
                        entity.IsDeleted = false;
                        entity.Id = null;
                        await AddAsync(entity);
                    }
                    UnitOfWork.Commit();

                }

                return GetResponse("", "SUCCESS_10");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_53", false);
            }
        }
        private void DeleteOldData(Guid MobilityEngineConfigurationId)
        {
            List<EMSMobilityEngineViolations> List = new List<EMSMobilityEngineViolations>();
            List = _violationsRepo.GetAll().ToList();
            if (List.Any())
                _violationsRepo.DeleteBulk(List);
            
        }
        public async Task<ServiceOutput> GetMobilityEngineViolations()
        {
            var Entity = mobilityEngineConfigurationRepository.GetAll(x => x.IsDeleted == false).FirstOrDefault();
            if(Entity != null)
            {
                var violationEntities = await _violationsRepo.GetAllAsync();
                if(violationEntities != null)
                {
                    var violationsList = new List<MobilityEngineConfigViolationsDto>();
                    violationsList = Mapper.Map<List<EMSMobilityEngineViolations>, List<MobilityEngineConfigViolationsDto>>(violationEntities.ToList());
                    return GetResponse(violationsList);
                }
                return GetResponse(null, "ERR_INT_01", false);

            }
            return GetResponse(null, "ERR_INT_01", false);
        }
    }
}
            
