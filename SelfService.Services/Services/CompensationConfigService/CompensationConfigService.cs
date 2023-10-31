using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using System;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Data;
using OfficeOpenXml;
using SelfService.Domain.Enum;
using SelfService.Domain.DTO.Attatchment;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Domain.DTO.CompensationConfigDto;
using System.Linq.Expressions;

namespace SelfService.Services.Services.CompensationConfigService
{
  public  class CompensationConfigService : ServiceResponse, ICompensationConfigService
    {

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IConfiguration _configuration;
        private readonly IK9ConfigurationsRepository _k9ConfigurationsRepository;
        private readonly IRelocationConfigurationsRepository _relocationConfigurationsRepository;
        private readonly IDistantLocationConfigurationsRepository _distantLocationConfigurationsRepository;
        private readonly ITransportationConfigurationsRepository _transportationConfigurationsRepository;
        private readonly IHousingConfigurationsRepository _housingConfigurationsRepository;
        private readonly IFieldPortAllowanceConfigurationsRepository _fieldPortAllowanceConfigurationsRepository;
        private readonly IJobApplicationCompensationDataRepository _jobApplicationCompensationDataRepository;
        private readonly IFileRepository _fileRepository;
        private readonly ICompensationConfigurationsRepository _comConfigRepository;
        private readonly string _fileDownload;
        public CompensationConfigService(IMapper mapper, IUnitOfWork uow, IConfiguration configuration, IK9ConfigurationsRepository k9ConfigurationsRepository,
       IRelocationConfigurationsRepository relocationConfigurationsRepository, IDistantLocationConfigurationsRepository distantLocationConfigurationsRepository,
        ITransportationConfigurationsRepository transportationConfigurationsRepository, IHousingConfigurationsRepository housingConfigurationsRepository,
        IFieldPortAllowanceConfigurationsRepository fieldPortAllowanceConfigurationsRepository, IJobApplicationCompensationDataRepository jobApplicationCompensationDataRepository, 
        IFileRepository fileRepository, ICompensationConfigurationsRepository comConfigRepository)
        {
            _uow = uow;
            _configuration = configuration;
            _mapper = mapper;
            _jobVacancyRepository = _uow.GetRepository<IJobVacancyRepository>();
            _k9ConfigurationsRepository = k9ConfigurationsRepository;
            _relocationConfigurationsRepository = relocationConfigurationsRepository;
            _distantLocationConfigurationsRepository = distantLocationConfigurationsRepository;
            _transportationConfigurationsRepository = transportationConfigurationsRepository;
            _housingConfigurationsRepository = housingConfigurationsRepository;
            _fieldPortAllowanceConfigurationsRepository = fieldPortAllowanceConfigurationsRepository;
            _jobApplicationCompensationDataRepository = jobApplicationCompensationDataRepository;
            _fileRepository = fileRepository;
            _comConfigRepository = comConfigRepository;
            _fileDownload = _configuration["MicroServicesBaseUrls:FileManagerService"]+ _configuration["FileManager:FileStorage"];
        }
        public async Task<ServiceOutput> SubmitFile(UploadFileRequest file)
        {
            try {
                var fileList = new List<IFormFile>();
                fileList.Add(file.File);
                var UploadFile = await _fileRepository.UploadFileEMS(fileList);
                if (UploadFile.Result == null)
                {
                    return GetResponse(null, "ERR_EMS_Internal_55", false);
                }

                var CompensationConfigurationsOld = _comConfigRepository.GetAll(x=>x.IsDeleted==false).FirstOrDefault();
                if (CompensationConfigurationsOld != null)
                {
                    CompensationConfigurationsOld.IsDeleted = true;
                    CompensationConfigurationsOld.ModifiedByName = file.UserName;
                    CompensationConfigurationsOld.ModifiedDate = DateTime.Now;

                    _comConfigRepository.Update(CompensationConfigurationsOld);
                }
                
                _comConfigRepository.Add(
                    new CompensationConfigurations
                    {
                        IsDeleted = false,
                        AttatchId = UploadFile.Result[0].Id,
                        FileName= UploadFile.Result[0].Name,
                        CreatedByName= file.UserName,
                        CreatedDate = DateTime.Now,
                        Url= _fileDownload +"/"+ UploadFile.Result[0].Id,
                    }
                    ) ;

                var transportConfigOld = _transportationConfigurationsRepository.GetAll();
                var housingConfigOld = _housingConfigurationsRepository.GetAll();
                var k9ConfigOld = _k9ConfigurationsRepository.GetAll();
                var distantlocationConfigOld = _distantLocationConfigurationsRepository.GetAll();
                var relocationConfigOld = _relocationConfigurationsRepository.GetAll();
                var fieldPortAllowanceConfigOld = _fieldPortAllowanceConfigurationsRepository.GetAll();

                _transportationConfigurationsRepository.DeleteRange(transportConfigOld);
                _housingConfigurationsRepository.DeleteRange(housingConfigOld);
                _k9ConfigurationsRepository.DeleteRange(k9ConfigOld);
                _distantLocationConfigurationsRepository.DeleteRange(distantlocationConfigOld);
                _relocationConfigurationsRepository.DeleteRange(relocationConfigOld);
                _fieldPortAllowanceConfigurationsRepository.DeleteRange(fieldPortAllowanceConfigOld);

                List<TransportationConfigurations> transportationConfigLst = new List<TransportationConfigurations>();
                List<HousingConfigurations> housingConfigLst = new List<HousingConfigurations>();
                List<K9Configurations> k9ConfigLst = new List<K9Configurations>();
                List<RelocationConfigurations> realocationConfigLst = new List<RelocationConfigurations>();
                List<DistantLocationConfigurations> distancLocationConfigLst = new List<DistantLocationConfigurations>();
                List<FieldPortAllowanceConfigurations> fieldPortAllownsConfigLst = new List<FieldPortAllowanceConfigurations>();

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (ExcelPackage package = new ExcelPackage(file.File.OpenReadStream()))
                {
                    ExcelWorksheet worksheetTransportation = package.Workbook.Worksheets["Transportation"];
                   
                    var lastRowIndex = worksheetTransportation.Dimension.End.Row;
                    for (int rowIndex = lastRowIndex; rowIndex >= 1 ; rowIndex--)//need to include this check in the next for loop
                    {
                        ExcelRange row = worksheetTransportation.Cells[rowIndex, 1, rowIndex, worksheetTransportation.Dimension.End.Column];

                        bool isEmpty = row.All(cell => cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));

                        if (isEmpty) worksheetTransportation.DeleteRow(rowIndex); 
                    }

                    int colCountTransportation = worksheetTransportation.Dimension.End.Column;
                    int rowCountTransportation = worksheetTransportation.Dimension.End.Row;     //get row count
                    
                    for (int row = 2; row <= rowCountTransportation; row++)
                    {
                        TransportationConfigurations transConfigObj = new TransportationConfigurations();
                            transConfigObj.LocationCode = worksheetTransportation.Cells[row, (int)CompensationConfigs.LocationCode].Value.ToString().Trim();
                            transConfigObj.LocationAR = worksheetTransportation.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                            transConfigObj.LocationEN = worksheetTransportation.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                            transConfigObj.Percentage = float.Parse(worksheetTransportation.Cells[row, (int)CompensationConfigs.Percentage].Value.ToString().Trim());
                            transConfigObj.MinSalary = float.Parse(worksheetTransportation.Cells[row, (int)CompensationConfigs.MinSalary].Value.ToString().Trim());
                            transConfigObj.MaxsSlary = float.Parse(worksheetTransportation.Cells[row, (int)CompensationConfigs.MaxsSlary].Value.ToString().Trim());
                        transportationConfigLst.Add(transConfigObj);
                    }
                    _transportationConfigurationsRepository.AddRange(transportationConfigLst);

                    ExcelWorksheet worksheetHousing = package.Workbook.Worksheets["Housing"];

                    var lastRowIndexHousing = worksheetHousing.Dimension.End.Row;
                    for (int rowIndex = lastRowIndexHousing; rowIndex >= 1; rowIndex--)//need to include this check in the next for loop
                    {
                        ExcelRange row = worksheetHousing.Cells[rowIndex, 1, rowIndex, worksheetHousing.Dimension.End.Column];

                        bool isEmpty = row.All(cell => cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));

                        if (isEmpty) worksheetHousing.DeleteRow(rowIndex);
                    }

                    int colCountHousing = worksheetHousing.Dimension.End.Column;
                    int rowCountHousing = worksheetHousing.Dimension.End.Row;     //get row count
                    
                    for (int row = 2; row <= rowCountHousing; row++)
                    {
                        HousingConfigurations housingConfigObj = new HousingConfigurations();
                        housingConfigObj.LocationCode = worksheetHousing.Cells[row, (int)CompensationConfigs.LocationCode].Value.ToString().Trim();
                        housingConfigObj.LocationAR = worksheetHousing.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        housingConfigObj.LocationEN = worksheetHousing.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        housingConfigObj.Percentage = float.Parse(worksheetHousing.Cells[row, (int)CompensationConfigs.Percentage].Value.ToString().Trim());
                        housingConfigObj.MinSalary = float.Parse(worksheetHousing.Cells[row, (int)CompensationConfigs.MinSalary].Value.ToString().Trim());
                        housingConfigObj.MaxsSlary = float.Parse(worksheetHousing.Cells[row, (int)CompensationConfigs.MaxsSlary].Value.ToString().Trim());
                        housingConfigLst.Add(housingConfigObj);
                    }
                    _housingConfigurationsRepository.AddRange(housingConfigLst);

                    ExcelWorksheet worksheetK9 = package.Workbook.Worksheets["K9"];

                    var lastRowIndexKg = worksheetK9.Dimension.End.Row;
                    for (int rowIndex = lastRowIndexKg; rowIndex >= 1; rowIndex--)//need to include this check in the next for loop
                    {
                        ExcelRange row = worksheetK9.Cells[rowIndex, 1, rowIndex, worksheetK9.Dimension.End.Column];

                        bool isEmpty = row.All(cell => cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));

                        if (isEmpty)  worksheetK9.DeleteRow(rowIndex);
                    }

                    int colCountK9 = worksheetK9.Dimension.End.Column;
                    int rowCountK9 = worksheetK9.Dimension.End.Row;     //get row count
                    
                    for (int row = 2; row <= rowCountK9; row++)
                    {
                        K9Configurations k9ConfigObj = new K9Configurations();
                        k9ConfigObj.LocationCode = worksheetK9.Cells[row, (int)CompensationConfigs.LocationCode].Value.ToString().Trim();
                        k9ConfigObj.LocationAR = worksheetK9.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        k9ConfigObj.LocationEN = worksheetK9.Cells[row, (int)CompensationConfigs.LocationName ].Value.ToString().Trim();
                        k9ConfigObj.PositionCode = worksheetK9.Cells[row, (int)CompensationConfigs.PositionCode].Value.ToString().Trim();
                        k9ConfigObj.PositionAR = worksheetK9.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        k9ConfigObj.PositionEN = worksheetK9.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        k9ConfigObj.Percentage = float.Parse(worksheetK9.Cells[row, (int)CompensationConfigs.Percentage].Value.ToString().Trim());
                        k9ConfigObj.MinSalary = float.Parse(worksheetK9.Cells[row, (int)CompensationConfigs.MinSalary].Value.ToString().Trim());
                        k9ConfigObj.MaxsSlary = float.Parse(worksheetK9.Cells[row, (int)CompensationConfigs.MaxsSlary].Value.ToString().Trim());
                        k9ConfigLst.Add(k9ConfigObj);
                    }
                    _k9ConfigurationsRepository.AddRange(k9ConfigLst);

                    ExcelWorksheet worksheetDistantLocation = package.Workbook.Worksheets["Distant Location"];
                    
                    var lastRowIndexDistantLocation = worksheetDistantLocation.Dimension.End.Row;
                    for (int rowIndex = lastRowIndexDistantLocation; rowIndex >= 1; rowIndex--)//need to include this check in the next for loop
                    {
                        ExcelRange row = worksheetDistantLocation.Cells[rowIndex, 1, rowIndex, worksheetDistantLocation.Dimension.End.Column];

                        bool isEmpty = row.All(cell => cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));

                        if (isEmpty) worksheetDistantLocation.DeleteRow(rowIndex);
                    }

                    int colCountDistantLocation = worksheetDistantLocation.Dimension.End.Column;
                    int rowCountDistantLocation = worksheetDistantLocation.Dimension.End.Row;     //get row count
                    
                    for (int row = 2; row <= rowCountDistantLocation; row++)
                    {
                        DistantLocationConfigurations distantLocationConfigObj = new DistantLocationConfigurations();
                        distantLocationConfigObj.LocationCode = worksheetDistantLocation.Cells[row, (int)CompensationConfigs.LocationCode].Value.ToString().Trim();
                        distantLocationConfigObj.LocationAR = worksheetDistantLocation.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        distantLocationConfigObj.LocationEN = worksheetDistantLocation.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        distantLocationConfigObj.PositionCode = worksheetDistantLocation.Cells[row, (int)CompensationConfigs.PositionCode].Value.ToString().Trim();
                        distantLocationConfigObj.PositionAR = worksheetDistantLocation.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        distantLocationConfigObj.PositionEN = worksheetDistantLocation.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        distantLocationConfigObj.Percentage = float.Parse(worksheetDistantLocation.Cells[row, (int)CompensationConfigs.Percentage].Value.ToString().Trim());
                        distantLocationConfigObj.MinSalary = float.Parse(worksheetDistantLocation.Cells[row, (int)CompensationConfigs.MinSalary].Value.ToString().Trim());
                        distantLocationConfigObj.MaxsSlary = float.Parse(worksheetDistantLocation.Cells[row, (int)CompensationConfigs.MaxsSlary].Value.ToString().Trim());
                        distancLocationConfigLst.Add(distantLocationConfigObj);
                    }
                    _distantLocationConfigurationsRepository.AddRange(distancLocationConfigLst);

                    ExcelWorksheet worksheetFieldPort = package.Workbook.Worksheets["FieldPort"];

                    var lastRowIndexFieldPort = worksheetFieldPort.Dimension.End.Row;
                    for (int rowIndex = lastRowIndexFieldPort; rowIndex >= 1; rowIndex--)//need to include this check in the next for loop
                    {
                        ExcelRange row = worksheetFieldPort.Cells[rowIndex, 1, rowIndex, worksheetFieldPort.Dimension.End.Column];

                        // check if all cells in the row are empty
                        bool isEmpty = row.All(cell => cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));

                        if (isEmpty)
                        {
                            worksheetFieldPort.DeleteRow(rowIndex);
                        }
                    }

                    int colCountFieldPort = worksheetFieldPort.Dimension.End.Column;
                    int rowCountFieldPort = worksheetFieldPort.Dimension.End.Row;     //get row count
                    
                    for (int row = 2; row <= rowCountFieldPort; row++)
                    {
                        FieldPortAllowanceConfigurations FieldPortConfigObj = new FieldPortAllowanceConfigurations();
                        FieldPortConfigObj.LocationCode = worksheetFieldPort.Cells[row, (int)CompensationConfigs.LocationCode].Value.ToString().Trim();
                        FieldPortConfigObj.LocationAR = worksheetFieldPort.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        FieldPortConfigObj.LocationEN = worksheetFieldPort.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        FieldPortConfigObj.PositionCode = worksheetFieldPort.Cells[row, (int)CompensationConfigs.PositionCode].Value.ToString().Trim();
                        FieldPortConfigObj.PositionAR = worksheetFieldPort.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        FieldPortConfigObj.PositionEN = worksheetFieldPort.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        FieldPortConfigObj.Percentage = float.Parse(worksheetFieldPort.Cells[row, (int)CompensationConfigs.Percentage].Value.ToString().Trim());
                        FieldPortConfigObj.MinSalary = float.Parse(worksheetFieldPort.Cells[row, (int)CompensationConfigs.MinSalary].Value.ToString().Trim());
                        FieldPortConfigObj.MaxsSlary = float.Parse(worksheetFieldPort.Cells[row, (int)CompensationConfigs.MaxsSlary].Value.ToString().Trim());
                        fieldPortAllownsConfigLst.Add(FieldPortConfigObj);
                    }
                    _fieldPortAllowanceConfigurationsRepository.AddRange(fieldPortAllownsConfigLst);

                    ExcelWorksheet worksheetRelocation = package.Workbook.Worksheets["Relocation"];

                    var lastRowIndexRelocation = worksheetRelocation.Dimension.End.Row;
                    for (int rowIndex = lastRowIndexRelocation; rowIndex >= 1; rowIndex--)//need to include this check in the next for loop
                    {
                        ExcelRange row = worksheetRelocation.Cells[rowIndex, 1, rowIndex, worksheetRelocation.Dimension.End.Column];

                        bool isEmpty = row.All(cell => cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));

                        if (isEmpty) worksheetRelocation.DeleteRow(rowIndex);
                    }

                    int colCountRelocation = worksheetRelocation.Dimension.End.Column;
                    int rowCountRelocation = worksheetRelocation.Dimension.End.Row;     //get row count
                    
                    for (int row = 2; row <= rowCountRelocation; row++)
                    {
                        RelocationConfigurations relocationConfigObj = new RelocationConfigurations();
                        relocationConfigObj.LocationCode = worksheetRelocation.Cells[row, (int)CompensationConfigs.LocationCode].Value.ToString().Trim();
                        relocationConfigObj.LocationAR = worksheetRelocation.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        relocationConfigObj.LocationEN = worksheetRelocation.Cells[row, (int)CompensationConfigs.LocationName].Value.ToString().Trim();
                        relocationConfigObj.PositionCode = worksheetRelocation.Cells[row, (int)CompensationConfigs.PositionCode].Value.ToString().Trim();
                        relocationConfigObj.PositionAR = worksheetRelocation.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        relocationConfigObj.PositionEN = worksheetRelocation.Cells[row, (int)CompensationConfigs.PositionName].Value.ToString().Trim();
                        relocationConfigObj.Percentage = float.Parse(worksheetRelocation.Cells[row, (int)CompensationConfigs.Percentage].Value.ToString().Trim());
                        relocationConfigObj.MinSalary = float.Parse(worksheetRelocation.Cells[row, (int)CompensationConfigs.MinSalary].Value.ToString().Trim());
                        relocationConfigObj.MaxsSlary = float.Parse(worksheetRelocation.Cells[row, (int)CompensationConfigs.MaxsSlary].Value.ToString().Trim());
                        relocationConfigObj.Longitude = float.Parse(worksheetRelocation.Cells[row, (int)CompensationConfigs.Longitude].Value.ToString().Trim());
                        relocationConfigObj.Latitude = float.Parse(worksheetRelocation.Cells[row, (int)CompensationConfigs.Latitude].Value.ToString().Trim());
                        realocationConfigLst.Add(relocationConfigObj);
                    }
                    _relocationConfigurationsRepository.AddRange(realocationConfigLst);


                    await _uow.CommitAsync();
                }

                return GetResponse("", "SUCCESS_10");
            }
            catch (Exception ex ) {
                return GetResponse(null, "ERR_INT_53", false);
            }
        }

        public async Task<ServiceOutput> GetcomConfig()
        {
            try
            {
                var query = _comConfigRepository.GetAll().Where(sc => sc.IsDeleted == false).FirstOrDefault();

                var data = _mapper.Map<CompensationConfigurations, CompensationConfigDto>(query);

                return GetResponse(data);
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
        //private dynamic deleteRowsEmpty(dynamic sheet)
        //{

        //}
    }

}
