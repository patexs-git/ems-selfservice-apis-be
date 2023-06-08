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

        public CompensationConfigService(IMapper mapper, IUnitOfWork uow, IConfiguration configuration, IK9ConfigurationsRepository k9ConfigurationsRepository,
       IRelocationConfigurationsRepository relocationConfigurationsRepository, IDistantLocationConfigurationsRepository distantLocationConfigurationsRepository,
        ITransportationConfigurationsRepository transportationConfigurationsRepository, IHousingConfigurationsRepository housingConfigurationsRepository,
        IFieldPortAllowanceConfigurationsRepository fieldPortAllowanceConfigurationsRepository, IJobApplicationCompensationDataRepository jobApplicationCompensationDataRepository)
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
        }
        public async Task<ServiceOutput> SubmitFile(List<IFormFile> file)
        {
            try {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files");
                string fileNameWithPath = Path.Combine(path, file[0].FileName);
                //  var filesPath = Directory.GetCurrentDirectory() + file[0].FileName;


                FileInfo existingFile = new FileInfo(fileNameWithPath);
                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    //get the first worksheet in the workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets["Transportation"];
                    int colCount = worksheet.Dimension.End.Column;  //get Column Count
                    int rowCount = worksheet.Dimension.End.Row;     //get row count
                    for (int row = 1; row <= rowCount; row++)
                    {
                        for (int col = 1; col <= colCount; col++)
                        {
                            Console.WriteLine(" Row:" + row + " column:" + col + " Value:" + worksheet.Cells[row, col].Value.ToString().Trim());
                        }
                    }
                }

                return GetResponse(null);
            }
            catch (Exception ex ) {
                return GetResponse(null, "ERR_INT_01", false);
            }
        }
    }
}
