using LinqKit;
using Newtonsoft.Json;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.Services.EMS;
using SelfService.Services.Services.EMS.Dto;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using SelfService.Services.Services.SpecialCircuTransferRequestService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using JobTitleDto = SelfService.Services.Services.EMSRotationRequestService.Dto.JobTitleDto;
using LocationDto = SelfService.Services.Services.EMSRotationRequestService.Dto.LocationDto;
using SectorDto = SelfService.Services.Services.EMSRotationRequestService.Dto.SectorDto;

namespace SelfService.Services.Services.EMSRotationRequestService
{
    public class EMSRotationRequestService : CrudService<EMSRotationCandidateDestination, EmsRotationCandidateDto, EmsRotationCandidateResponse>, IEMSRotationRequestService
    {
        private readonly IFileRepository _fileRepository;
        private readonly ISpecialCircuTransferRequestInternalServices _specialCircuTransferRequestInternalServices;
        private readonly IUnitOfWork _uow;
        private readonly IEMSService _emsService;
        private readonly IEMSRotationCandidateRepository _emsRotationCandidateOriginalRepository;
        private readonly IIRequestRepository _requestRepository;
        public EMSRotationRequestService(IServiceBaseParameter<EMSRotationCandidateDestination, Guid?> businessBaseParameter, IFileRepository fileRepository
            , ISpecialCircuTransferRequestInternalServices specialCircuTransferRequestInternalServices, IUnitOfWork uow,
            IEMSService emsService, IEMSRotationCandidateRepository emsRotationCandidateOriginalRepository, IIRequestRepository requestRepository) : base(businessBaseParameter)
        {
            _fileRepository = fileRepository;
            _specialCircuTransferRequestInternalServices = specialCircuTransferRequestInternalServices;
            _uow = uow;
            _emsService = emsService;
            _emsRotationCandidateOriginalRepository = emsRotationCandidateOriginalRepository;
            _requestRepository = requestRepository;
        }

        public async Task<NewJobRotationRequest> PrepareFormForInitiate(Guid fileId, string requestorder)
        {
            try
            {
                NewJobRotationRequest res = new NewJobRotationRequest();
                MachMapReqDto machMapReqDto;
                var file = await _fileRepository.GetBase64ByFileId(fileId);
                string data = file.data;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                ExcelPackage package = ConvertBase64ToExcelPackage(data);
                List<EmsRotationCandidateDto> listofCandidates = await ConvertExcelToList(package);

                foreach (var item in listofCandidates)
                {
                    var itemdata = await _emsService.GetVacancyJobInfoByPositionId(item.PositionCode);
                    if (itemdata.Result.Data != null)
                    {
                        GetVacancyJobInfoDto alterdata = itemdata.Result.Data as GetVacancyJobInfoDto;
                        // get hrbp
                        var hrbp = await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto()
                        {
                            DepartmentId = alterdata.DepartmentId,
                            DivisionId = alterdata.DivisionId,
                            GeneralDepId = alterdata.GeneralDepartmentId,
                            SectorId = alterdata.SectorId,
                            JobTitelId = PendingOn.EMSHRBusinessPartner
                        });
                        if (hrbp != null) item.HRBPUser = hrbp.FocalPoint.Id;
                        res.HRBusinessPartnersList = new List<string>();
                        if (!res.HRBusinessPartnersList.Any(x => x == item.HRBPUser))
                        {
                            res.HRBusinessPartnersList.Add(item.HRBPUser);
                        }

                        // get compensation user
                        var compensationUser = await _specialCircuTransferRequestInternalServices.GetByCriteria(new MachMapReqDto()
                        {
                            DepartmentId = alterdata.DepartmentId,
                            DivisionId = alterdata.DivisionId,
                            GeneralDepId = alterdata.GeneralDepartmentId,
                            SectorId = alterdata.SectorId,
                            JobTitelId = PendingOn.EMSCompensation
                        });
                        if (compensationUser != null) item.CompensationUser = compensationUser.FocalPoint.Id;
                        res.compensationTeamList = new List<string>();
                        if (!res.compensationTeamList.Any(x => x == item.CompensationUser))
                        {
                            res.compensationTeamList.Add(item.CompensationUser);
                        }
                        await Repository.AddAsync(new EMSRotationCandidateDestination
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = item.EmployeeId,
                            DepartmentId = alterdata.DepartmentId,
                            DepartmentAr = alterdata.Department,
                            DepartmentEn = alterdata.Department,
                            GeneralDepartmentId = alterdata.GeneralDepartmentId,
                            RequestOrder = requestorder

                        });
                        await _emsRotationCandidateOriginalRepository.AddAsync(new EMSRotationCandidate
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = item.EmployeeId,
                            HRBPFocalPoint = item.HRBPUser,
                            CompensationFocalPoint = item.CompensationUser,
                            DepartmentId = alterdata.DepartmentId,
                            DepartmentAr = alterdata.Department,
                            DepartmentEn = alterdata.Department,
                            GeneralDepartmentId = alterdata.GeneralDepartmentId,
                            RequestOrder = requestorder
                        });
                        await _uow.CommitAsync();
                        //var entity = await Repository.FirstOrDefaultAsync(x => x.EmployeeId == item.EmployeeId);
                        //if (entity != null)
                        //{
                        //    entity.HRBPUser = item.HRBPUser;
                        //    entity.CompensationUser = item.CompensationUser;
                        //    await Repository.AddAsync(entity);
                        //    await _uow.CommitAsync();
                        //}
                    }


                }

                return res;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<ServiceOutput> GetAllCandidateListAsync(RotationCandidateListFilter model)
        {
            var request = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == model.RequestOrder);
            if (request == null) return null;
            model.IsSenBack = request.StatusId == (int)Status.SentBack && model.Level == "3";
            var (totalCount, data) = await Repository.FindPagedAsync(predicate: BuildPredicate(model), skip: (model.PageNumber - 1) * model.PageSize, take: model.PageSize
                        );

            return GetPaginatedResponse(data, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.PageSize)));
        }

        private Expression<Func<EMSRotationCandidateDestination, bool>> BuildPredicate(RotationCandidateListFilter model)
        {
            var predicate = PredicateBuilder.New<EMSRotationCandidateDestination>(true);
            //if (model.RequestOrder != null) predicate.And(x => x.RequestOrder == model.RequestOrder);
            //if (model.SectorId != null) predicate.And(x => x.SectorId == model.SectorId);
            //if (model.CompensationUser != null) predicate.And(x => x.CompensationUser == model.CompensationUser);
            //if (model.EmployeeId != null) predicate.And(x => x.EmployeeId == model.EmployeeId);
            //if (model.HRBPUser != null) predicate.And(x => x.HRBPUser == model.HRBPUser);
            //if (model.JobId != null) predicate.And(x => x.JobId == model.JobId.ToString());
            //if (model.LocationId != null) predicate.And(x => x.FuturePortId == model.LocationId);
            //if (model.IsSenBack) predicate.And(x => x.IsSendBack == model.IsSenBack);
            return predicate;
        }

        public async Task<ServiceOutput> GetRotationProccessFilterAsync(string requestOrder)
        {
            var emps = await Repository.FindAllSelectAsync(predicate: x => x.RequestOrder == requestOrder, select: x => new EmployeeDto
            {
                Id = x.EmployeeId,
                NameAr = x.EmployeeNameAr,
                NameEn = x.EmployeeNameEn
            }
            );
            var sectors = await Repository.FindAllSelectAsync(predicate: x => x.RequestOrder == requestOrder, select: x => new SectorDto
            {
                Id = x.SectorId,
                NameAr = x.SectorAr,
                NameEn = x.SectorEn
            }
                        );
            var locations = await Repository.FindAllSelectAsync(predicate: x => x.RequestOrder == requestOrder, select: x => new LocationDto
            {
                Id = x.LocationId,
                NameAr = x.LocationAr,
                NameEn = x.LocationEn
            }
                            );
            var jobs = await Repository.FindAllSelectAsync(predicate: x => x.RequestOrder == requestOrder, select: x => new JobTitleDto
            {
                Id = "",
                NameAr = x.PositionTitleAr,
                NameEn = x.PositionTitleEn
            }
                            );
            var res = new RotationCandidateFilterResponse
            {
                Employees = emps.ToArray(),
                Jobs = jobs.ToArray(),
                Locations = locations.ToArray(),
                Sectors = sectors.ToArray(),

            };
            return GetResponse(res);
        }

        public async Task<ServiceOutput> SaveCompensationData(CompensationDataDto data)
        {
            try
            {
                var entity = await Repository.FindAsync(data.Id);
                if (entity != null)
                {
                    entity.LastCompensationData = JsonConvert.SerializeObject(data.value);
                    await Repository.UpdateAsync(entity);
                    await _uow.CommitAsync();
                }
                return GetResponse(entity);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<ServiceOutput> SaveFutureData(FutureDataDto data)
        {
            try
            {
                var entity = await Repository.FindAsync(data.Id);
                if (entity != null)
                {
                    entity.HRBPData = JsonConvert.SerializeObject(data.value);
                    await Repository.UpdateAsync(entity);
                    await _uow.CommitAsync();
                }
                return GetResponse(entity);
            }
            catch (Exception)
            {

                throw;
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

        private async Task<List<EmsRotationCandidateDto>> ConvertExcelToList(ExcelPackage packagefile)
        {
            List<EmsRotationCandidateDto> objectList = new List<EmsRotationCandidateDto>();

            using (var package = packagefile)
            {
                var worksheet = package.Workbook.Worksheets["original"]; // Assuming the data is in the first worksheet

                int rowCount = worksheet.Dimension.Rows;

                // Loop through each row in the worksheet
                for (int row = 2; row <= rowCount; row++) // Assuming the first row is the header
                {
                    EmsRotationCandidateDto obj = new EmsRotationCandidateDto();

                    // Assuming the data is in columns A, B, and C
                    obj.EmployeeId = worksheet.Cells[row, 1].Value?.ToString();
                    obj.PositionCode = worksheet.Cells[row, 2].Value?.ToString();
                    //obj.GeneralDepartmentId = int.Parse(worksheet.Cells[row, 5].Value?.ToString());
                    //obj.DepartmentId = int.Parse(worksheet.Cells[row, 6].Value?.ToString());
                    // obj.DevisionId = int.Parse(worksheet.Cells[row, 7].Value?.ToString());
                    objectList.Add(obj);
                }
            }

            return objectList;
        }

        public async Task<ServiceOutput> ExemptCandidates(List<string> data)
        {
            try
            {
                var entity = await Repository.FindAllAsync(x => data.Contains(x.EmployeeId));
                foreach (var item in entity)
                {
                    //item.IsExempt = true;
                }
                Repository.UpdateRange(entity);
                await _uow.CommitAsync();
                return GetResponse(entity);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<ServiceOutput> SendBackUpdateForCompensation(List<CompensationSendBackModel> data)
        {
            try
            {

                // var entity = await Repository.FindAllAsync(x => data.Contains(x.EmployeeId));
                foreach (var item in data)
                {
                    var entity = await Repository.FindAsync(item.Id);
                    if (entity != null)
                    {
                        entity.DidCompensationDirectorSendBack = true;
                        entity.CompensationDirectorSendBackComment = item.CompensationSendBackComment;
                    }
                    await Repository.UpdateAsync(entity);
                    await _uow.CommitAsync();
                }
                return GetResponse(data);
            }
            catch (Exception)
            {

                throw;
            }
        }

        //public async Task<bool> UpdateCandidateListAsync(List<EmsRotationCandidateDto> data)
        //{
        //    try
        //        {
        //        foreach (var item in data)
        //        {
        //            var entity = await Repository.FirstOrDefaultAsync(x => x.EmployeeId == item.EmployeeId);
        //            if (entity!=null)
        //            {
        //                entity.HRBPUser = item.HRBPUser;
        //                entity.CompensationUser = item.CompensationUser;
        //                await Repository.UpdateAsync(entity);
        //            }
        //        }

        //        return true;

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
    }
}
