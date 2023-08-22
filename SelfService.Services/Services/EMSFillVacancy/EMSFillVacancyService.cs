using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EMSFillVacancyService;
using SelfService.Services.Services.JobInternal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.EntityFramework;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using SelfService.Integration.Repositories.EMSRepository;
using ServiceStack;
using OfficeOpenXml;
using SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto;
using LinqKit;
using System.Linq.Expressions;
using SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto;
using System.Globalization;
using System.Threading;
using Antlr.Runtime.Tree;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using SelfService.Services.Common.Dtos;

namespace SelfService.Services.Services.EMSFillVacancy
{
    public class EMSFillVacancyService : ServiceResponse, IEMSFillVacancyService
    {
        private readonly IJobVacancyRepository _jobVacancyRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IEMSMobilityFillVacancyRepository _fillVacancyRepo;
        private readonly IEMSMobilityFillVacancyCandidateRepository _fillVacancyCandidateRepo;
        private readonly IBpmRepository _bpmRepository;
        private readonly IEMSRepository _emsRepository;
        private readonly IRequestStatusRepository _requestStatusRepository;
        private readonly IFireForgetRepositoryHandler _fireForgetRepositoryHandler;

        public EMSFillVacancyService(IUnitOfWork uow,IMapper mapper, IJobVacancyRepository jobVacancyRepository,
            IBpmRepository bpmRepository, IEMSRepository emsRepository, IEMSMobilityFillVacancyCandidateRepository fillVacancyCandidateRepo,
            IFireForgetRepositoryHandler fireForgetRepositoryHandler,
            IRequestStatusRepository requestStatusRepository
            //,IEMSMobilityFillVacancyRepository fillVacancyRepo
            )
        {
            _uow = uow;
            _jobVacancyRepository = jobVacancyRepository;
            _fillVacancyRepo = _uow.GetRepository<IEMSMobilityFillVacancyRepository>();
            //_fillVacancyRepo = fillVacancyRepo;
            _fillVacancyCandidateRepo = fillVacancyCandidateRepo;
            _mapper = mapper;
            _bpmRepository = bpmRepository;
            _fireForgetRepositoryHandler = fireForgetRepositoryHandler;
            _requestStatusRepository = requestStatusRepository;
        }
        public async Task<ServiceOutput> GetVacancyDetails(string code)
        {
            var MyJob = await _jobVacancyRepository.FirstOrDefaultAsync(x => x.Code == code, include:
                src => src.Include(ta => ta.Request)
                    .Include(ta => ta.RequestStatus));
            var MyJobdata = _mapper.Map<JobVacancy, FillVacancyDetailsDto>(MyJob);
            return GetResponse(MyJobdata);
        }

        public async Task<ServiceOutput> GetVacancyList(FillVacancyListFilterDto filter)
        {
            var MyJobdata = new List<FillVacancyListDto>();
            //var x = filter.VacancyList.Contains("Fill1234");
            var MyJob = await _jobVacancyRepository.FindPagedAsync(x =>
             (x.ToBeRecruited.Value && x.JobStatusId == 1  //&& x.Code == "Fill1234"
             
             && (
             ((filter.From == null && filter.To == null) || (filter.From <= x.CreatedDate && filter.To >= x.CreatedDate)) &&
             ( filter.Location == null || (filter.Location.Count() > 0 &&filter.Location == x.LocationCode)) &&
             (filter.Sector == null || (filter.Sector.Count() > 0 &&  filter.Sector == x.SectorCode)) &&
             (filter.VacancyList == null || (filter.VacancyList.Count() > 0 && filter.VacancyList.Contains(x.Code)))
             )

                ),
            skip: (int)filter.Skip, 
            take: (int)filter.Take == 0 ? 10 : (int)filter.Take);
            MyJobdata = _mapper.Map<List<JobVacancy>, List<FillVacancyListDto>>(MyJob.Item2.ToList());

            foreach (var job in MyJobdata)
            {
                var existEntity = await _fillVacancyRepo.FirstOrDefaultAsync(x => (x.VacancyCode == job.Code), 
                    include: src => src.Include(ta => ta.Status));
                if( existEntity != null)
                {
                    job.RequestOrder = existEntity.RequestOrder;
                    job.RequestDate = existEntity.RequestDate;
                    job.StatusId = existEntity.StatusId;
                    job.StatusAr = existEntity.Status.NameAr;
                    job.StatusEn = existEntity.Status.NameEn;
                }
                else
                {
                    job.RequestOrder = null;
                    job.RequestDate = null;
                    job.StatusId = null;
                    job.StatusAr = null;
                    job.StatusEn = null;
                }
            };
            if(filter.Status!=null && filter.Status.Count() > 0)
            {
                MyJobdata = MyJobdata.FindAll(x => filter.Status.Contains(x.StatusId.ToString()));
            }
            if (MyJobdata == null)
                return GetResponse(null, null, false);


            return GetResponse(new { count = MyJob.Item1, jobData = MyJobdata });

        }

        public async Task<ServiceOutput> CreateFillVacancyRequest(FillVacancyRequestDto fillVacancyRequestDto)
        {
            try
            {
                if (fillVacancyRequestDto == null)
                {
                    return GetResponse(null, "ERR_EMS_53", false);
                }
                var existEntity = await _fillVacancyRepo.FirstOrDefaultAsync(x => x.RequestOrder == fillVacancyRequestDto.RequestOrder);

                if (existEntity == null)
                {
                    var entity = _mapper.Map<EMSMobilityFillVacancy>(fillVacancyRequestDto);
                    await _fillVacancyRepo.AddAsync(entity);
                }
                

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        public async Task<ServiceOutput> UpdateFillVacancyRequest(FillVacancyUpdateRequestDto fillVacancyRequestDto)
        {
            try
            {
                if (fillVacancyRequestDto == null)
                {
                    return GetResponse(null, "ERR_EMS_53", false);
                }
                var existEntity = await _fillVacancyRepo.FirstOrDefaultAsync(x => x.RequestOrder == fillVacancyRequestDto.RequestOrder);
                var entity = _mapper.Map<EMSMobilityFillVacancy>(fillVacancyRequestDto);

                if (existEntity != null)
                {
                    entity.Id = existEntity.Id;
                    await _fillVacancyRepo.UpdateAsync(entity);
                }

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> GetVacancyCandidatesPerRequest(FillVacancyCandidateFilterDto filter) 
        {
            var data = new List<FillVacancyCandidateListDto>();

            var Candidates = await _fillVacancyCandidateRepo.FindPagedAsync(x =>
            (x.RequestOrder == filter.RequestOrder && 
            ((filter.IsSelected != null && x.IsSelected == filter.IsSelected) ||
            (filter.IsSelected == null 
            && (x.EmployeeId == filter.EmployeeId || filter.EmployeeId==null) 
            && (x.JobCode == filter.EmployeeJobCode || filter.EmployeeJobCode == null) 
            && (x.LocationCode == filter.LocationCode || filter.LocationCode == null))
            )),
            skip: (int)filter.Skip, take: (int)filter.Take == 0 ? 10 : (int)filter.Take,
            orderBy : c=>c.OrderByDescending(can=>can.Score)
            );

            data = _mapper.Map<List<EMSMobilityFillVacancyCandidate>, List<FillVacancyCandidateListDto>>(Candidates.Item2.ToList());

            if (data == null)
                return GetResponse(null, null, false);


            return GetResponse(new { count = Candidates.Item1, jobData = data });

        }

        public async Task<ServiceOutput> SaveVacancyCandidate(FillVacancyCandidateDto Candidate)
        {
            try
            {
                if (Candidate == null)
                {
                    return GetResponse(null, "ERR_EMS_53", false);
                }
                var existEntity = await _fillVacancyCandidateRepo.FirstOrDefaultAsync(x => x.RequestOrder == Candidate.RequestOrder && x.EmployeeId == Candidate.EmployeeId);
                var entity = _mapper.Map<EMSMobilityFillVacancyCandidate>(Candidate);

                if (existEntity == null)
                {
                    await _fillVacancyCandidateRepo.AddAsync(entity);
                }
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> SetVacancySelectedCandidate(Guid Id)
        {
            try
            {
                var Entity = await _fillVacancyCandidateRepo.FirstOrDefaultAsync(x => x.Id == Id);

                if (Entity != null)
                {
                    Entity.IsSelected = true;
                    await _fillVacancyCandidateRepo.UpdateAsync(Entity);
                }

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
       
        public async Task<ServiceOutput> BpmFetchVacancyCandidates(BpmCandidatesFillingVacancyReq bpmCandidatesFillingVacancyReq)
        {
            try
            {
                var bpmResult = await _bpmRepository.BpmCandidatesFillingVacancy(bpmCandidatesFillingVacancyReq);

                if (bpmResult == null)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.BpmFaild, bpmCandidatesFillingVacancyReq.RequestId);
                    return GetResponse((int)FillingCandidateStatus.BpmFaild, "ERR_INT_59", false);
                }
                if (bpmResult.Candidates == null)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.NotFoundCandidates, bpmCandidatesFillingVacancyReq.RequestId);
                    return GetResponse((int)FillingCandidateStatus.NotFoundCandidates, "ERR_INT_60", false);
                }
               
               bool resSubmit =await SubmiteCadidateVacancy(bpmResult.Candidates, bpmCandidatesFillingVacancyReq.RequestId);
                if (resSubmit == false)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.CandidateSubmiteFiald, bpmCandidatesFillingVacancyReq.RequestId);
                    return GetResponse((int)FillingCandidateStatus.CandidateSubmiteFiald, "ERR_Internal_23", false);
                }

                await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.CandidatePreparing, bpmCandidatesFillingVacancyReq.RequestId);
                return GetResponse((int)FillingCandidateStatus.CandidatePreparing, "SUCCESS_10");
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        public async Task<ServiceOutput> BpmGetScoreCandidatesEmpIds(CandidatesFillingVacancyByEmpIdsReq candidatesGetScoreByEmpIdsReq)
        {
            try
            {
                BpmCandidatesFillingVacancyByEmpIdsReq bpmCandidatesGetScoreByEmpIdsReq = new BpmCandidatesFillingVacancyByEmpIdsReq {
                    RequestId = candidatesGetScoreByEmpIdsReq.RequestId,
                    Candidates =new List<BpmEmpIdsForCandidate>()
                };
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (ExcelPackage package = new ExcelPackage(candidatesGetScoreByEmpIdsReq.File.OpenReadStream()))
                {
                    ExcelWorksheet worksheetEmpIds = package.Workbook.Worksheets["EmpIds"];
                    int colCountEmpIds = worksheetEmpIds.Dimension.End.Column;
                    int rowCountEmpIds = worksheetEmpIds.Dimension.End.Row;     //get row count
                    for (int row = 2; row <= rowCountEmpIds; row++)
                    {
                        BpmEmpIdsForCandidate empObj = new BpmEmpIdsForCandidate();
                        empObj.EmployeeId = worksheetEmpIds.Cells[row, 1].Value.ToString().Trim();

                        bpmCandidatesGetScoreByEmpIdsReq.Candidates.Add(empObj);
                    }
                }
                var bpmResult = await _bpmRepository.BpmCandidatesFillingVacancyByFileEmpIds(bpmCandidatesGetScoreByEmpIdsReq);

                if (bpmResult == null)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.BpmFaild, bpmCandidatesGetScoreByEmpIdsReq.RequestId);
                    return GetResponse((int)FillingCandidateStatus.BpmFaild, "ERR_INT_59", false);
                }
                bool resSubmit = await SubmiteCadidateVacancy(bpmResult.Candidates, bpmCandidatesGetScoreByEmpIdsReq.RequestId);
                if (resSubmit == false)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.CandidateSubmiteFiald, bpmCandidatesGetScoreByEmpIdsReq.RequestId);
                    return GetResponse((int)FillingCandidateStatus.CandidateSubmiteFiald, "ERR_Internal_23", false);
                }
                await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.CandidatePreparing, bpmCandidatesGetScoreByEmpIdsReq.RequestId);
                return GetResponse((int)FillingCandidateStatus.CandidatePreparing, "SUCCESS_10");
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
       
        public async Task<ServiceOutput> GetVacancyCandidate(GetCandidatesVacancyReq filter)
        {
            try
            {
                CandidatesVacancyResponse candVacancyRespons = new CandidatesVacancyResponse();
                var mobVacncyFilling = _fillVacancyRepo.GetAll(x => x.RequestOrder == filter.RequestId).FirstOrDefault();
                
                if (mobVacncyFilling !=null && mobVacncyFilling.CandidateStatusCode == (int)FillingCandidateStatus.CandidateReady)
                {
                    filter.Take = filter.Take == 0 ? 10 : filter.Take;
                    var (totalCount, data) = await _fillVacancyCandidateRepo.FindPagedAsync(PredicateBuilderFunctionForVacancyCandidate(filter),
                                                   skip: (int)filter.Skip,
                                                  take: (int)filter.Take,
                                                  orderBy: c => c.OrderByDescending(can => can.TotaleScore));
                    var candidatesVacancyList = _mapper.Map<List<EMSMobilityFillVacancyCandidate>, List<GetCandidatesVacancyResponse>>(data.ToList());


                    candVacancyRespons.CandidateStatusCode = (int)FillingCandidateStatus.CandidateReady;
                    candVacancyRespons.Candidates = candidatesVacancyList;
                    candVacancyRespons.TotalCount = totalCount;
                    candVacancyRespons.PagesCount = Convert.ToInt32(Math.Ceiling((double)totalCount / filter.Take));
                 
                    return GetResponse(candVacancyRespons);
                }
                candVacancyRespons.CandidateStatusCode = mobVacncyFilling==null?null:mobVacncyFilling.CandidateStatusCode;
                return GetResponse(candVacancyRespons);

            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
         
        }
        public async Task<ServiceOutput> GetCandidateDetials(GetCandidateDetialsReq candidatesDetialsReq)
        {
            try
            {
                var candidateEntity = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == candidatesDetialsReq.RequestId&& x.EmployeeId== candidatesDetialsReq.EmployeeId).FirstNonDefault();
                var candidateDetials = _mapper.Map<EMSMobilityFillVacancyCandidate, GetCandidateDetialsRespons>(candidateEntity);
                return GetResponse(candidateDetials);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }
        public bool UpdateCadidateVacancy(string requestOrder)
        {
            try
            {
                _fireForgetRepositoryHandler.Execute(async (repository, intgRepositiry) =>
                {
                    List<EMSMobilityFillVacancyCandidate> cadidateSubmitList = new List<EMSMobilityFillVacancyCandidate>();
                    var candidatesList = repository.GetAll(x => x.RequestOrder == requestOrder).ToList();
                    foreach (var candidat in candidatesList)
                    {
                        var employeeInfo = await intgRepositiry.GetEmployeeInfoById(candidat.EmployeeId);
                        candidat.EmployeeNameAr = employeeInfo.NameAr;
                        candidat.EmployeeNameEn = employeeInfo.NameEn;
                        candidat.SectorCode = employeeInfo.SectorId;
                        candidat.SectorAR = employeeInfo.SectorAr;
                        candidat.SectorEN = employeeInfo.SectorEn;
                        candidat.GeneralDepartmentCode = employeeInfo.GeneralDepartmentId;
                        candidat.GeneralDepartmentAR = employeeInfo.GeneralDepartmentAr;
                        candidat.GeneralDepartmentEN = employeeInfo.GeneralDepartmentEn;
                        candidat.DepartmentCode = employeeInfo.DepartmentId;
                        candidat.DepartmentAR = employeeInfo.DepartmentAr;
                        candidat.DepartmentEN = employeeInfo.DepartmentEn;
                        candidat.DevisionCode = employeeInfo.DivisionId;
                        candidat.DevisionAR = employeeInfo.DivisionAr;
                        candidat.DevisionEN = employeeInfo.DivisionEn;
                        candidat.SectionCode = employeeInfo.SectionId;
                        candidat.SectionAR = employeeInfo.SectionAr;
                        candidat.SectionEN = employeeInfo.SectionEn;
                        candidat.UnitCode = employeeInfo.UnitId;
                        candidat.UnitAR = employeeInfo.UnitAr;
                        candidat.UnitEN = employeeInfo.UnitEn;
                        candidat.LocationCode = employeeInfo.LocationId;
                        candidat.LocationAR = employeeInfo.LocationAr;
                        candidat.LocationEN = employeeInfo.LocationEn;
                        candidat.JobCode = employeeInfo.JobCode;
                        candidat.JobTitleAR = employeeInfo.JobTitleAr;
                        candidat.JobTitleEN = employeeInfo.JobTitleEn;
                        candidat.RequestOrder = requestOrder;
                        candidat.MobilityIndex = candidat.MobilityIndex;
                        candidat.SpecialCaseScore = candidat.SpecialCaseScore;
                        candidat.TotaleScore = candidat.TotaleScore;

                        // cadidateSubmitList.Add(cadidateSubmit);
                    }
                    repository.UpdateListItmes(candidatesList);

                });
                return true; ;
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        #region 
        private async Task<bool> SubmiteCadidateVacancy(List<BpmCandidatesForFillingVacancy> candidatesList, string requestOrder)
        {
            List<EMSMobilityFillVacancyCandidate> cadidateSubmitList = new List<EMSMobilityFillVacancyCandidate>();
            decimal specialCaseScore, mobilityIndex;
            foreach (var candidat in candidatesList)
            {
                specialCaseScore = candidat.SpecialCaseScore == null ? 0 : decimal.Parse(candidat.SpecialCaseScore);
                mobilityIndex = candidat.MobilityIndex == null ? 0 : decimal.Parse(candidat.MobilityIndex);
                EMSMobilityFillVacancyCandidate cadidateSubmit = new EMSMobilityFillVacancyCandidate
                {
                    EmployeeId=candidat.EmployeeId,
                    RequestOrder = requestOrder,
                    MobilityIndex = mobilityIndex,
                    SpecialCaseScore = specialCaseScore,
                    TotaleScore = specialCaseScore+mobilityIndex
                };
                cadidateSubmitList.Add(cadidateSubmit);
            }
            await _fillVacancyCandidateRepo.AddRangeAsync(cadidateSubmitList);
            var affectedRows = await _uow.CommitAsync();

            if (affectedRows <= 0)
            {
                return false;
            }

            return true;
        }
        private async Task<ServiceOutput> UpdateEMSMobilityFillVacancy(int CandidateStatusCode, string requestOrder)
        {
            try
            {
                var mobVacncyFilling = await _fillVacancyRepo.GetAsync(x => x.RequestOrder == requestOrder);
                if (mobVacncyFilling == null)
                {
                    var addMobVacncyFilling = new EMSMobilityFillVacancy { CandidateStatusCode = CandidateStatusCode, RequestOrder = requestOrder };
                    _fillVacancyRepo.Add(addMobVacncyFilling);
                }
                else
                {
                    mobVacncyFilling.CandidateStatusCode = CandidateStatusCode;
                    _fillVacancyRepo.Update(mobVacncyFilling);
                }
                _uow.Commit();
                return null;
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        private Expression<Func<EMSMobilityFillVacancyCandidate, bool>> PredicateBuilderFunctionForVacancyCandidate(GetCandidatesVacancyReq filter)
        {
            var predicate = PredicateBuilder.New<EMSMobilityFillVacancyCandidate>(true);
            predicate = predicate.And(item => item.RequestOrder == filter.RequestId);
            if (filter == null)
                return predicate;
            if (!String.IsNullOrEmpty(filter.EmployeeId))
                predicate = predicate.And(item => item.EmployeeId == filter.EmployeeId);

            if (!String.IsNullOrEmpty(filter.JobCode))
                predicate = predicate.And(item => item.JobCode==filter.JobCode);

            if (!String.IsNullOrEmpty(filter.LocationCode))
                predicate = predicate.And(item => item.LocationCode==filter.LocationCode);

            if (!String.IsNullOrEmpty(filter.SectoreCode))
                predicate = predicate.And(item => item.SectorCode==filter.SectoreCode);
            return predicate;
        }
       
        #endregion

        #region DDLs
        public async Task<ServiceOutput> GetAllVacancy()
        {
            try
            {
                var vac = await _jobVacancyRepository.GetAllAsync(x => (x.ToBeRecruited.Value && x.JobStatusId == 1));
                if (!vac.Any())
                    return GetResponse(null);

                var data = vac.Select(a => new DDLDto
                {
                    Id = a.Code,
                    NameEn = a.JobTitleEN,
                    NameAr = a.JobTitleAR
                });

                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        
        
        public async Task<ServiceOutput> GetAllLocation()
        {
            try
            {
                var vac = await _fillVacancyRepo.GetAllAsync();
                if (!vac.Any())
                    return GetResponse(null);

                var data = vac.GroupBy(v=>v.LocationCode).Select(l => l.FirstOrDefault()).Select(a=> new DDLDto
                {
                    Id = a.LocationCode,
                    NameEn = a.LocationEN,
                    NameAr = a.LocationAR
                });

                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        
        public async Task<ServiceOutput> GetAllSector()
        {
            try
            {
                var vac = await _fillVacancyRepo.GetAllAsync();
                if (!vac.Any())
                    return GetResponse(null);

                var data = vac.GroupBy(v=>v.SectorCode).Select(l => l.FirstOrDefault()).Select(a=> new DDLDto
                {
                    Id = a.SectorCode,
                    NameEn = a.SectorEN,
                    NameAr = a.SectorAR
                });

                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        
        public async Task<ServiceOutput> GetAllCandidatesJobTitles(string RequestOrder)
        {
            try
            {
                var candidates = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == RequestOrder);
                if (!candidates.Any())
                    return GetResponse(null);

                var data = candidates.GroupBy(v => v.JobCode).Select(l => l.FirstOrDefault()).Select(a => new DDLDto
                {
                    Id = a.JobCode,
                    NameEn = a.JobTitleEN,
                    NameAr = a.JobTitleAR
                });

                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        public async Task<ServiceOutput> GetAllCandidatesLocations(string RequestOrder)
        {
            try
            {
                var candidates = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == RequestOrder);
                if (!candidates.Any())
                    return GetResponse(null);

                var data = candidates.GroupBy(v => v.LocationCode).Select(l => l.FirstOrDefault()).Select(a => new DDLDto
                {
                    Id = a.LocationCode,
                    NameEn = a.LocationEN,
                    NameAr = a.LocationAR
                });

                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        
        #endregion
    }
}
