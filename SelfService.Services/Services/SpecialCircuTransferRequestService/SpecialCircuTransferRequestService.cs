using System;
using System.Collections.Generic;
using System.Text;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService
{
    public class SpecialCircuTransferRequestService : CrudService<SpecialCircuTransferRequest, AddSpecialCircuTransferRequestDto, SpecialCircuTransferRequestDto>, ISpecialCircuTransferRequestService
    {
        #region fields

        private readonly ILogger<SpecialCircuTransferRequestService> _logger;

        #endregion fields

        public SpecialCircuTransferRequestService(IServiceBaseParameter<SpecialCircuTransferRequest, Guid?> parameters,
            ILogger<SpecialCircuTransferRequestService> logger) : base(parameters)
        {
            _logger = logger;
        }

        public async Task<ServiceOutput> creatSpecialCircuTransferRequest(AddSpecialCircuTransferRequestDto specialCircuTransferRequest)
        {
            TransferSpecialCircuLevelConfigCommonModel modelDetials = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(specialCircuTransferRequest.SPCircTransReqLevelConfigrationDetails);
            if (IsAssignLevelConfig(modelDetials,null))
            {
                return GetResponse(null, "ERR_Data_Insert_Before_32", false);
            }
            var result = await AddAsync(specialCircuTransferRequest);
            return GetResponse(result, "SUCCESS_09");
        }

        public async Task<ServiceOutput> UpdateSpecialCircuTransferRequest(AddSpecialCircuTransferRequestDto specialCircuTransferRequest)
        {
            TransferSpecialCircuLevelConfigCommonModel modelDetials = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(specialCircuTransferRequest.SPCircTransReqLevelConfigrationDetails);

            if (IsAssignLevelConfig(modelDetials, specialCircuTransferRequest.Id))
            {
                return GetResponse(null, "ERR_Data_Insert_Before_33", false);
            }
            var result = await UpdateAsync(specialCircuTransferRequest);
            return GetResponse(result, "SUCCESS_10");
        }

        public async Task<ServiceOutput> DeleteSpecialCircuTransferRequest(Guid SpId)
        {
            var result = await DeleteAsync(SpId);
            return GetResponse(result, "SUCCESS_11");
        }

        public async Task<ServiceOutput> GetSpecialCircuTransferRequest(SpecialCircuTrasnferReqFilter filter)
        {
            //var specialCircuTransferRequest = Repository.GetAll()
            //    .Select(p => new {
            //    p.Id,
            //    Name = JsonValue(p.Json, $"$.{nameof(PI.Name)}"),
            //    Price = Convert.ToDecimal(JsonValue(p.Json, $"$.{nameof(PI.Price)}"))
            //});


            int totalCount = Repository.GetAll().Count();

            var specialCircuTransferRequest = Repository.GetAll().OrderByDescending(el => el.CreatedDate).Select(i => new SpecialCircuTrasnferReqListViewDto
            {
                Id=i.Id,

                //JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
                JobTitleNameAr = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.NameAr,
                JobTitleNameEn =JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.NameEn,

              //  SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
                SectorNameAr = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.NameAr,
                SectorNameEn = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.NameEn,

              //  GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
                GeneralDepNameAr = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.NameAr,
                GeneralDepNameEn = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.NameEn,

               // DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
                DepartmentNameAr = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.NameAr,
                DepartmentNameEn = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.NameEn,

               // DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
                DivisionNameAr = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.NameAr,
                DivisionNameEn = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.NameEn,

               // FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id,
                FocalPointNameAr = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.NameAr,
                FocalPointNameEn = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.NameEn,

            })
            .Skip(filter.Skip).Take(filter.Take).ToList();

            //var specialCircuTransferRequest = Repository.GetAll().FirstOrDefault();
            //var name = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(specialCircuTransferRequest.SPCircTransReqLevelConfigrationDetails);//.JobTitle.NameAr;
            //name.Value("jobTile");


            //Mapper.Map<IEnumerable<SpecialCircuTransferRequest>, IEnumerable<SpecialCircuTrasnferReqListViewDto>>(
            //    specialCircuTransferRequest);
            return GetPaginatedResponse(specialCircuTransferRequest, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / filter.Take)));
        }

        public async Task<ServiceOutput> GetSpecialCircuTransferRequestById(Guid specialCircuTransfeId)
        {
            var specialCircuTransferRequest = (await Repository.GetSingleAsync(x => x.Id == specialCircuTransfeId, x => x));


            var data = Mapper.Map<SpecialCircuTransferRequest, SpecialCircuTransferRequestDto>(specialCircuTransferRequest);

            return GetResponse(data);
        }

        public async Task<ServiceOutput> MachMapReq(MachMapReqDto machMaPReq)
        {

            // var result = Repository.GetAll().Select(i => new SpecialCircuTrasnferReqLevelLookupsIdsDto
            // {
            //     Id = i.Id,
            //     JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
            //     SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
            //     GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
            //     DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
            //     DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
            //     FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id

            // }).Where(x => x.JobTitleId == machMaPReq.JobTitelId && x.SectorId == machMaPReq.SectorId &&
            //( ((x.GeneralDepId == machMaPReq.GeneralDepId)!= false) && (x.GeneralDepId == null) ) &&
            // ( x.DepartmentId == machMaPReq.DepartmentId) && 
            //  (x.DivisionId == machMaPReq.DivisionId)
            //  ).FirstOrDefault();


            var result = Repository.GetAll().Select(i => new SpecialCircuTrasnferReqLevelLookupsIdsDto
            {
                Id = i.Id,
                JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
                SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
                GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
                DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
                DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
                FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id

            }).Where(x => x.JobTitleId == machMaPReq.JobTitelId && x.SectorId == machMaPReq.SectorId && x.GeneralDepId == machMaPReq.GeneralDepId &&
             x.DepartmentId == machMaPReq.DepartmentId && x.DivisionId == machMaPReq.DivisionId).FirstOrDefault();

            if (result == null)
            {

                result = Repository.GetAll().Select(i => new SpecialCircuTrasnferReqLevelLookupsIdsDto
                {
                    Id = i.Id,
                    JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
                    SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
                    GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
                    DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
                    DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
                    FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id

                }).Where(x => x.JobTitleId == machMaPReq.JobTitelId && x.SectorId == machMaPReq.SectorId && (x.GeneralDepId == machMaPReq.GeneralDepId) && (x.DepartmentId == machMaPReq.DepartmentId)
                 && (x.DivisionId == null)).FirstOrDefault();

            }
            if (result == null)
            {
                result = Repository.GetAll().Select(i => new SpecialCircuTrasnferReqLevelLookupsIdsDto
                {
                    Id = i.Id,
                    JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
                    SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
                    GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
                    DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
                    DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
                    FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id

                }).Where(x => x.JobTitleId == machMaPReq.JobTitelId && x.SectorId == machMaPReq.SectorId && (x.GeneralDepId == machMaPReq.GeneralDepId) &&
                 (x.DepartmentId == null) && (x.DivisionId == null)).FirstOrDefault();


            }
            if (result == null)
            {

                result = Repository.GetAll().Select(i => new SpecialCircuTrasnferReqLevelLookupsIdsDto
                {
                    Id = i.Id,
                    JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
                    SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
                    GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
                    DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
                    DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
                    FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id

                }).Where(x => x.JobTitleId == machMaPReq.JobTitelId && x.SectorId == machMaPReq.SectorId && x.GeneralDepId == null &&
                 x.DepartmentId == null
                 && x.DivisionId == null).FirstOrDefault();

            }
            if (result == null)
            {
                return GetResponse(null);
            }
            return GetResponse(result.FocalPointId);



        }

        private bool IsAssignLevelConfig (TransferSpecialCircuLevelConfigCommonModel lookupsForAddInLevel,Guid? id){
            bool isContainSameLookup = Repository.GetAll().Select(i => new SpecialCircuTrasnferReqLevelLookupsIdsDto
            {
                Id = i.Id,
                JobTitleId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).JobTitel.Id,
                 SectorId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Sector.Id,
                 GeneralDepId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).GeneralDepartment.Id,
                 DepartmentId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Department.Id,
                 DivisionId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).Division.Id,
                FocalPointId = JsonConvert.DeserializeObject<TransferSpecialCircuLevelConfigCommonModel>(i.SPCircTransReqLevelConfigrationDetails).FocalPoint.Id
               
            }).Where(x => (x.Id!= id || id==null ) && x.JobTitleId == lookupsForAddInLevel.JobTitel.Id && x.SectorId == lookupsForAddInLevel.Sector.Id &&
             x.GeneralDepId== lookupsForAddInLevel.GeneralDepartment.Id && x.DepartmentId == lookupsForAddInLevel.Department.Id
             && x.DivisionId== lookupsForAddInLevel.Division.Id).Any();

            return isContainSameLookup;
         }


    }
}