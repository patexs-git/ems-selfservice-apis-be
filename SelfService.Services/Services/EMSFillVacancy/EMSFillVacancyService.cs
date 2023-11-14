using AutoMapper;
using DocumentFormat.OpenXml.EMMA;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EMSFillVacancy;
using SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto;
using SelfService.Domain.Enum;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmCandidatesFillingVacancy;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Responses;
using SelfService.Services.Services.EMS.Dto;
using SelfService.Services.Services.EMSFillVacancy.Enum;
using SelfService.Services.Services.EMSFillVacancyService;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Entities;
using Youxel.EntityFramework;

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
        private readonly IEMSScoreCriteriaEmployeeConfigurationRepository _emsScoreCriteriaEmployeeConfigurationRepository;


        public EMSFillVacancyService(IUnitOfWork uow,IMapper mapper, IJobVacancyRepository jobVacancyRepository,
            IBpmRepository bpmRepository, IEMSRepository emsRepository, IEMSMobilityFillVacancyCandidateRepository fillVacancyCandidateRepo,
            IFireForgetRepositoryHandler fireForgetRepositoryHandler,
            IRequestStatusRepository requestStatusRepository
            ,IEMSMobilityFillVacancyRepository fillVacancyRepo,
            IEMSScoreCriteriaEmployeeConfigurationRepository emsScoreCriteriaEmployeeConfigurationRepository
            )
        {
            _uow = uow;
            _jobVacancyRepository = jobVacancyRepository;
            //_fillVacancyRepo = _uow.GetRepository<IEMSMobilityFillVacancyRepository>();
            _fillVacancyRepo = fillVacancyRepo;
            _fillVacancyCandidateRepo = fillVacancyCandidateRepo;
            _mapper = mapper;
            _bpmRepository = bpmRepository;
            _fireForgetRepositoryHandler = fireForgetRepositoryHandler;
            _requestStatusRepository = requestStatusRepository;
            _emsRepository = emsRepository;
            _emsScoreCriteriaEmployeeConfigurationRepository = emsScoreCriteriaEmployeeConfigurationRepository;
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

            //var MyJobdata = new List<FillVacancyListDto>();
            ////var x = filter.VacancyList.Contains("Fill1234");
            //var MyJob = await _jobVacancyRepository.FindAllAsync(x =>
            // (x.ToBeRecruited.Value && x.RequestStatusId == 1  //&& x.Code == "Fill1234"

            // && (
            // //((filter.From == null && filter.To == null) || (filter.From <= x.CreatedDate && filter.To >= x.CreatedDate)) &&
            // ( filter.Location == null || (filter.Location.Count() > 0 &&filter.Location == x.LocationCode)) &&
            // (filter.Sector == null || (filter.Sector.Count() > 0 &&  filter.Sector == x.SectorCode)) &&
            // (filter.VacancyList == null || (filter.VacancyList.Count() > 0 && filter.VacancyList.Contains(x.Code)))
            // )
            // && (filter.SearchTxt==null || x.JobTitleEN.Contains(filter.SearchTxt) || x.JobTitleEN.Contains(filter.SearchTxt))
            //    )

            //);

            //MyJobdata = _mapper.Map<List<JobVacancy>, List<FillVacancyListDto>>(MyJob.OrderByDescending(x=>x.CreatedDate).ToList());

            //foreach (var job in MyJobdata)
            //{
            //    var existEntityList = await _fillVacancyRepo.FindAllAsync(x => 
            //    (x.VacancyCode == job.Code && x.StatusId != (int)FillVacancyStatusEnum.Rejected), 
            //        include: src => src.Include(ta => ta.Status),
            //        orderBy: x=> x.OrderByDescending(a=>a.RequestDate));
            //    var existEntity = existEntityList.FirstOrDefault();
            //    if ( existEntity != null)
            //    {
            //        job.RequestOrder = existEntity.RequestOrder;
            //        job.RequestDate = existEntity.RequestDate;
            //        job.StatusId = existEntity.StatusId;
            //        job.StatusAr = existEntity.Status.NameAr;
            //        job.StatusEn = existEntity.Status.NameEn;
            //    }
            //    else
            //    {
            //        job.RequestOrder = null;
            //        job.RequestDate = null;
            //        job.StatusId = null;
            //        job.StatusAr = null;
            //        job.StatusEn = null;
            //    }
            //};

            //if(filter.Status!=null && filter.Status.Count() > 0)
            //{
            //    MyJobdata = MyJobdata.FindAll(x => filter.Status.Contains(x.StatusId.ToString()));
            //}
            //if(filter.From != null && filter.To != null)
            //{
            //    MyJobdata = MyJobdata.FindAll(x=>filter.From.Value.Date <= x.RequestDate&& filter.To.Value.Date >= x.RequestDate);
            //}
            List<FillVacancyListDto> MyJobdata = _fillVacancyRepo.GetFillVacancies(filter);
            if (MyJobdata == null)
                return GetResponse(null, null, false);

            return GetResponse(new { count = MyJobdata.Count, jobData = MyJobdata.Skip((int)filter.Skip).Take((int)filter.Take) });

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
                           
                EMSMobilityFillVacancy entity = null;
                if (existEntity == null)
                {
                    entity = _mapper.Map<EMSMobilityFillVacancy>(fillVacancyRequestDto);
                    await _fillVacancyRepo.AddAsync(entity);
                }
                

                var affectedRows = await _uow.CommitAsync();
                _fillVacancyRepo.DeattacheEntity(entity);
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

                if (existEntity != null)
                {
                    existEntity.StatusId = fillVacancyRequestDto.StatusId;
                    await _fillVacancyRepo.UpdateAsync(existEntity);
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

        public async Task<ServiceOutput> SetVacancySelectedCandidate(GetUnSelectedCandidatesReq req)
        {
            try
            {
                var Entity = await _fillVacancyCandidateRepo.FirstOrDefaultAsync(x => x.RequestOrder == req.RequestId && x.EmployeeId ==req.SelectedEmployeeId);

                if (Entity != null)
                {
                    Entity.IsSelected = true;
                    await _fillVacancyCandidateRepo.UpdateAsync(Entity);
                }

                var FillVacancyEntity = await _fillVacancyRepo.FirstOrDefaultAsync(x => x.RequestOrder == req.RequestId);

                FillVacancyEntity.EmployeeLocationCode = Entity.LocationCode;
                FillVacancyEntity.EmployeeLocationEN = Entity.LocationEN;
                FillVacancyEntity.EmployeeLocationAR = Entity.LocationAR;

                await _fillVacancyRepo.UpdateAsync(FillVacancyEntity);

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
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.BpmFaild, bpmCandidatesFillingVacancyReq);
                    return GetResponse((int)FillingCandidateStatus.BpmFaild, "ERR_INT_59", false);
                }
                if (bpmResult.Candidates == null)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.NotFoundCandidates, bpmCandidatesFillingVacancyReq);
                    return GetResponse((int)FillingCandidateStatus.NotFoundCandidates, "ERR_INT_60", false);
                }
               
               bool resSubmit =await SubmiteCadidateVacancy(bpmResult.Candidates, bpmCandidatesFillingVacancyReq.RequestId);
                if (resSubmit == false)
                {
                    await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.CandidateSubmiteFiald, bpmCandidatesFillingVacancyReq);
                    return GetResponse((int)FillingCandidateStatus.CandidateSubmiteFiald, "ERR_Internal_23", false);
                }

                await UpdateEMSMobilityFillVacancy((int)FillingCandidateStatus.CandidatePreparing, bpmCandidatesFillingVacancyReq);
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
                    if (rowCountEmpIds < 2)
                        return GetResponse(null, "ERR_Internal_23", false);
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
                        candidat.JobCode = employeeInfo.PositionId;
                        candidat.JobTitleAR = employeeInfo.JobTitleAr;
                        candidat.JobTitleEN = employeeInfo.JobTitleEn;
                        candidat.RequestOrder = requestOrder;
                        candidat.MobilityIndex = candidat.MobilityIndex;
                        candidat.SpecialCaseScore = candidat.SpecialCaseScore;
                        candidat.TotaleScore = candidat.TotaleScore;
                        candidat.HiringDate = employeeInfo.HiringDate;
                        candidat.MaritalStatusEn = employeeInfo.MaritalStatusEn;
                        candidat.MaritalStatusAr = employeeInfo.MaritalStatusAr;
                        candidat.CategoryEn = employeeInfo.CategoryEn;
                        candidat.CategoryAr = employeeInfo.CategoryAr;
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
            if (candidatesList.Any()) DeleteVacancyCandidates(requestOrder);
            List<EMSMobilityFillVacancyCandidate> cadidateSortedList = new List<EMSMobilityFillVacancyCandidate>();
            List<EMSMobilityFillVacancyCandidate> cadidateSubmitList = new List<EMSMobilityFillVacancyCandidate>();

            var mobilityFillVacancy = _fillVacancyRepo.GetAll(x => x.RequestOrder == requestOrder).FirstOrDefault();

            decimal specialCaseScore, mobilityIndex;
            foreach (var candidat in candidatesList)
            {
                specialCaseScore = candidat.SpecialCaseScore == null ? 0 : decimal.Parse(candidat.SpecialCaseScore);
                mobilityIndex = candidat.MobilityIndex == null ? 0 : decimal.Parse(candidat.MobilityIndex);
                EMSMobilityFillVacancyCandidate cadidateSubmit = new EMSMobilityFillVacancyCandidate
                {
                    EmployeeId = candidat.EmployeeId,
                    RequestOrder = requestOrder,
                    MobilityIndex = mobilityIndex,
                    SpecialCaseScore = specialCaseScore,
                    TotaleScore = specialCaseScore + mobilityIndex,
                    EmsMobilityFillVacancyId = mobilityFillVacancy.Id
                };
                cadidateSubmitList.Add(cadidateSubmit);
            }
            cadidateSortedList = cadidateSubmitList.OrderByDescending(x => x.TotaleScore).ToList();
            for (int i = 0; i < cadidateSortedList.Count; i++)
            {
                cadidateSortedList[i].Rank = i + 1;
            }
            await _fillVacancyCandidateRepo.AddRangeAsync(cadidateSortedList);

            var affectedRows = await _uow.CommitAsync();



            if (affectedRows <= 0)
            {
                return false;
            }



            return true;
        }
        private async Task<bool> DeleteVacancyCandidates( string requestOrder)
        {
            List<EMSMobilityFillVacancyCandidate> cadidateList = new List<EMSMobilityFillVacancyCandidate>();
            cadidateList = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == requestOrder).ToList();
            if(cadidateList.Any())
            _fillVacancyCandidateRepo.DeleteBulk(cadidateList);
            //var affected= _uow.Commit();
            return true;
        }
        private async Task<ServiceOutput> UpdateEMSMobilityFillVacancy(int CandidateStatusCode, BpmCandidatesFillingVacancyReq fillingVacancyReq)
        {
            try
            {

                var mobVacncyFilling = await _fillVacancyRepo.GetAsync(x => x.RequestOrder == fillingVacancyReq.RequestId);
                if (mobVacncyFilling == null)
                {
                    var vacancyJobInfo = await _jobVacancyRepository.GetAsync(x => x.Code == fillingVacancyReq.PositionCode);
                    var addMobVacncyFilling = new EMSMobilityFillVacancy 
                    { 
                        CandidateStatusCode = CandidateStatusCode, 
                        RequestOrder = fillingVacancyReq.RequestId,
                        RequestId = fillingVacancyReq.Id,
                        StatusId = fillingVacancyReq.RequestStatusId,
                        VacancyCode = fillingVacancyReq.PositionCode,
                        VacancyGrade = vacancyJobInfo.PayGradCode,
                        VacancyJobTitleCode = vacancyJobInfo.Code,
                        VacancyJobTitleEN = vacancyJobInfo.JobTitleEN,
                        VacancyJobTitleAR = vacancyJobInfo.JobTitleAR,
                        RequestDate = fillingVacancyReq.RequestDate,
                        SectorCode = vacancyJobInfo.SectorCode,
                        SectorEN = vacancyJobInfo.SectorEN,
                        SectorAR = vacancyJobInfo.SectorAR,
                        LocationCode = vacancyJobInfo.LocationCode,
                        LocationAR = vacancyJobInfo.LocationEN,
                        LocationEN = vacancyJobInfo.LocationAR,
                    };
                    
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
        private async Task<ServiceOutput> UpdateEMSMobilityFillVacancy(int CandidateStatusCode, string requestOrder)
        {
            try
            {
                var mobVacncyFilling = await _fillVacancyRepo.GetAsync(x => x.RequestOrder == requestOrder);
                mobVacncyFilling.CandidateStatusCode = CandidateStatusCode;
                _fillVacancyRepo.Update(mobVacncyFilling);
                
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
            
            if (filter.isSelected != null && filter.isSelected==false)
                predicate = predicate.And(item => item.IsSelected!=true);
            return predicate;
        }
       
        #endregion

        #region DDLs
        public async Task<ServiceOutput> GetAllVacancy()
        {
            try
            {
                var vac = await _jobVacancyRepository.GetAllAsync(x => (x.ToBeRecruited.Value && x.JobStatusId == 1 && x.RequestStatusId != (int)FillVacancyStatusEnum.Closed));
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
                var vac = await _jobVacancyRepository.GetAllAsync(x=>x.LocationCode!=null);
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
                var vac = await _jobVacancyRepository.GetAllAsync(x=>x.SectorCode!=null);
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
                var candidates = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == RequestOrder && x.JobCode!=null);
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
                var candidates = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == RequestOrder && x.LocationCode != null);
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
        public async Task<ServiceOutput> GetUnSelectedVacancyCandidates(GetUnSelectedCandidatesReq filter)
        {
            try
            {
                List<GetCandidatesVacancyResponse> candVacancyRespons = new List<GetCandidatesVacancyResponse>();
                var mobVacncyFilling = _fillVacancyRepo.GetAll(x => x.RequestOrder == filter.RequestId).FirstOrDefault();

                if (mobVacncyFilling != null && mobVacncyFilling.CandidateStatusCode == (int)FillingCandidateStatus.CandidateReady)
                {
                    var data = await _fillVacancyCandidateRepo.FindAllAsync(
                        x => (
                        x.EmployeeId != filter.SelectedEmployeeId && x.RequestOrder == filter.RequestId && x.Rank < filter.SelectedEmployeeRank
                        )
                      );
                    var candidatesVacancyList = _mapper.Map<List<EMSMobilityFillVacancyCandidate>, List<GetCandidatesVacancyResponse>>(data.ToList());
                   
                    return GetResponse(candidatesVacancyList);
                }
                return GetResponse(candVacancyRespons);

            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }

        public async Task<ServiceOutput> GetSelectedVacancyCandidate(string RequestId)
        {
            try
            {
                var candidateEntity = _fillVacancyCandidateRepo.GetAll(x => x.RequestOrder == RequestId && x.IsSelected ==true).FirstNonDefault();
                var candidateDetials = _mapper.Map<EMSMobilityFillVacancyCandidate, GetCandidateDetialsRespons>(candidateEntity);
                return GetResponse(candidateDetials);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }

        public async Task<ServiceOutput> SaveVacancyCandidatesSelectionReasons(SaveCandidatesSelectionReasons candidatesList)
        {
            try
            {
                List<EMSMobilityFillVacancyCandidate> candidates = new List<EMSMobilityFillVacancyCandidate>();
                foreach (var candidat in candidatesList.Candidates)
                {
                    var Can = _fillVacancyCandidateRepo.GetAll(x => x.EmployeeId == candidat.EmployeeId && x.RequestOrder == candidatesList.RequestId).FirstOrDefault(a=> candidates.All(c=>c.Id != a.Id));  // to avoid fetching same employee record if it is duplicated in db as we didn't validate duplicated candidates ids in uploaded sheet 
                    Can.UnSelectReason = candidat.Reason;
                    candidates.Add(Can);
                }
                _fillVacancyCandidateRepo.UpdateRange(candidates);
                var selected = _fillVacancyCandidateRepo.Get(x => x.EmployeeId == candidatesList.SelectedCandidate && x.RequestOrder == candidatesList.RequestId);
                selected.IsSelected = true;
                _fillVacancyCandidateRepo.Update(selected);

                var affectedRows = await _uow.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }catch(Exception e)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        #endregion

        public async Task<ServiceOutput> ExportJobVacancies(FillVacancyListFilterDto filter)
        {
            try
            {
                //var vac = await _jobVacancyRepository.GetAllAsync(x => (x.ToBeRecruited.Value && x.JobStatusId == 1));
                //if (!vac.Any())
                //    return GetResponse(null);

                //var data = _mapper.Map<List<JobVacancy>, List<FillVacancyExportDto>>(vac.ToList());
                
                //foreach (var job in data)
                //{
                //    var existEntity = await _fillVacancyRepo.FirstOrDefaultAsync(x => (x.VacancyCode == job.Code),
                //        include: src => src.Include(ta => ta.Status));
                //    if (existEntity != null)
                //    {
                //        job.RequestOrder = existEntity.RequestOrder;
                //        job.RequestDate = existEntity.RequestDate;
                //        job.StatusAr = existEntity.Status.NameAr;
                //        job.StatusEn = existEntity.Status.NameEn;
                //    }
                //    else
                //    {
                //        job.RequestOrder = null;
                //        job.RequestDate = null;
                //    }
                //};
                List<FillVacancyExportDto> MyJobdata = _fillVacancyRepo.GetFillVacanciesForExport(filter);
                return GetResponse(MyJobdata);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }
        public async Task<ServiceOutput> ExportJobVacancyCandidates(string requestOrder)
        {
            try
            {
                var cand = await _fillVacancyCandidateRepo.GetAllAsync(x => x.RequestOrder == requestOrder);
                if (!cand.Any())
                    return GetResponse(null);

                var data = _mapper.Map<List<EMSMobilityFillVacancyCandidate>, List<FillVacancyCandidateExportDto>>(cand.ToList());
                foreach(var can in data)
                {
                    var employeeSeizureScores = (await _emsScoreCriteriaEmployeeConfigurationRepository.FindAllAsync(s => s.EmployeeCode == can.EmployeeId && s.ValidDate >= DateTime.Now,
                            include: src => src.Include(s => s.EMSScoreCriteriaConfiguration)))
                            ?.Select(s => s.EMSScoreCriteriaConfiguration.Score);
                    can.SeizureScore = employeeSeizureScores.Any() ? (decimal)employeeSeizureScores.Sum() : 0;
                }
                return GetResponse(data);
            }
            catch (Exception)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> UpdateEMSFillVacancyStatus(int StatusId, string requestOrder)
        {
            try
            {
                var mobVacncyFilling = await _fillVacancyRepo.GetAsync(x => x.RequestOrder == requestOrder);
                if(mobVacncyFilling != null && mobVacncyFilling.StatusId != StatusId && StatusId!=0)
                {
                    mobVacncyFilling.StatusId = StatusId;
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

        
    }
}
