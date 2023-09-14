using AutoMapper;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.Services.EMSScoreCriteriaConfigurationService.DTO;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.EMSScoreCriteriaConfigurationService
{
    public class EMSScoreCriteriaConfigurationService :ServiceResponse, IEMSScoreCriteriaConfigurationService
    {
        private readonly IEMSScoreCriteriaConfigurationRepository _scoreCriteriaRepo;
        private readonly IEMSScoreCriteriaEmployeeConfigurationRepository _scoreCriteriaEmployeeRepo;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileRepository _fileRepository;

        public EMSScoreCriteriaConfigurationService(IMapper mapper, 
            IEMSScoreCriteriaConfigurationRepository scoreCriteriaConfigurationRepository,
            IEMSScoreCriteriaEmployeeConfigurationRepository scoreCriteriaEmployeeConfigurationRepository,
            IUnitOfWork uow, IFileRepository fileRepository
            )
        {
            _scoreCriteriaRepo = scoreCriteriaConfigurationRepository;
            _scoreCriteriaEmployeeRepo = scoreCriteriaEmployeeConfigurationRepository;
            _mapper = mapper;
            _uow = uow;
            _fileRepository = fileRepository;
        }
        public async Task<ServiceOutput> AddCriteria(AddEditCriteriaRequest Request)
        {
            var model = _mapper.Map<EMSScoreCriteriaConfiguration>(Request);
            var fileList = new List<IFormFile>();
            fileList.Add(Request.EmployeesSheet);
            var UploadFile = await _fileRepository.UploadFileEMS(fileList);
            if (UploadFile.Result == null)
            {
                return GetResponse(null, "ERR_EMS_Internal_55");
            }
            model.SheetId = UploadFile.Result[0].Id;
            model.SheetName = UploadFile.Result[0].Name;
            model.SheetUrl = UploadFile.Result[0].Url;

            EMSScoreCriteriaConfiguration uploaded = await _scoreCriteriaRepo.AddAsync(model);
            
            bool res = await UploadEmployees(Request.EmployeesSheet, uploaded.Id);
            if(res == false)
                return GetResponse(null, "ERR_Internal_23");

            return GetResponse(true, "SUCCESS_09");
        }
        private async Task<bool> UploadEmployees(IFormFile sheet, Guid CriteriaId,bool isUpdate=false)
        {
            if (sheet == null) return false;
            using (ExcelPackage package = new ExcelPackage(sheet.OpenReadStream()))
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                ExcelWorksheet workSheet = package.Workbook.Worksheets["Sheet1"];
                int colCount = workSheet.Dimension.End.Column;
                int rowCount = workSheet.Dimension.End.Row;
                List<EMSScoreCriteriaEmployeeConfiguration> List = new List<EMSScoreCriteriaEmployeeConfiguration>();
                if (rowCount < 2)
                    return false;
                for (int row = 2; row <= rowCount; row++)
                {
                    DateTime date;
                    if (DateTime.TryParse(workSheet.Cells[row, 2].Value.ToString(), out date))
                    {
                        EMSScoreCriteriaEmployeeConfiguration item = new EMSScoreCriteriaEmployeeConfiguration();
                        item.EmployeeCode = workSheet.Cells[row, 1].Value.ToString().Trim();
                        item.ValidDate = date;
                        item.EMSScoreCriteriaConfigurationId = CriteriaId;
                        List.Add(item);
                    }
                }
                if(isUpdate ==true) DeleteCriteriaEmployees(CriteriaId);
                await _scoreCriteriaEmployeeRepo.AddRangeAsync(List);

                await _uow.CommitAsync();
                return true;
            }

        }
        private void DeleteCriteriaEmployees(Guid? UpdatedCriteriaId)
        {
            List<EMSScoreCriteriaEmployeeConfiguration> List = new List<EMSScoreCriteriaEmployeeConfiguration>();
            List = _scoreCriteriaEmployeeRepo.GetAll(x=>x.EMSScoreCriteriaConfigurationId == UpdatedCriteriaId).ToList();
            if (List.Any())
                _scoreCriteriaEmployeeRepo.DeleteBulk(List);

        }
        public async Task<ServiceOutput> DeleteCriteria(Guid CriteriaId)
        {
            DeleteCriteriaEmployees(CriteriaId);
            _scoreCriteriaRepo.Delete(CriteriaId);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

            return GetResponse(null, "SUCCESS_11");
        }

        public async Task<ServiceOutput> EditCriteria(AddEditCriteriaRequest Request)
        {
            var entity = await _scoreCriteriaRepo.GetAsync(x => x.Id == Request.Id);
            if(entity != null)
            {
                var model = _mapper.Map<EMSScoreCriteriaConfiguration>(Request);
                if (Request.EmployeesSheet != null)
                {
                    var fileList = new List<IFormFile>();
                    fileList.Add(Request.EmployeesSheet);
                    var UploadFile = await _fileRepository.UploadFileEMS(fileList);
                    if (UploadFile.Result == null)
                    {
                        return GetResponse(null, "ERR_EMS_Internal_55");
                    }
                    model.SheetId = UploadFile.Result[0].Id;
                    model.SheetName = UploadFile.Result[0].Name;
                    model.SheetUrl = UploadFile.Result[0].Url;
                }
                else
                {
                    model.SheetId = entity.SheetId;
                    model.SheetName = entity.SheetName;
                    model.SheetUrl = entity.SheetUrl;
                }
                EMSScoreCriteriaConfiguration updated = await _scoreCriteriaRepo.UpdateAsync(model);
                await _uow.CommitAsync();
                await UploadEmployees(Request.EmployeesSheet, updated.Id,true);
                
                return GetResponse(true, "SUCCESS_10");
            }
            return GetResponse(null, "ERR_Internal_23");
        }

        public async Task<ServiceOutput> GetAllCriteria(CriteriaListFilter filter)
        {
            var result = await _scoreCriteriaRepo.GetAllAsync();
            var data = _mapper.Map< List<EMSScoreCriteriaConfiguration> ,List<CriteriaList>>(result.ToList());
            return GetResponse(new { data=data.Skip((int)filter.Skip).Take((int)filter.Take), totalCount =data.Count});
        }
    }
}
