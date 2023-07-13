using AutoMapper;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.AdminDashboard;
using SelfService.Domain.Enum;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.OracleRepository;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using SelfService.Entities.Enum;
using SelfService.Services.Services.AdminDashboard.Dto;
using SelfService.Services.Services.AdminDashboard.Enum;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using SelfService.Domain.DTO.JobApplication;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;

namespace SelfService.Services.Services.AdminDashboard
{
    public class AdminDashboardService : ServiceResponse, IAdminDashboardService
    {
        private readonly Language _language;
        private readonly MicroServicesUrls _urls;
        private readonly IIRequestRepository _requestRepository;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IUserCacheService _userCacheService;
        private readonly IOracleRepository _oracleRepository;
        private readonly IAdminDashboardRequestRepository _adminDashboardRequestRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public AdminDashboardService(
           IServiceBaseParameter<AdminDashboardRequestList, Guid?> parameters,
            MicroServicesUrls urls, IIRequestRepository requestRepository,
            ISelfServiceValidation selfServiceValidation,
            IConfiguration configuration,
            IUserCacheService userCacheService, IOracleRepository oracleRepository,
            IAdminDashboardRequestRepository adminDashboardRequestRepository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _adminDashboardRequestRepository = adminDashboardRequestRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _urls = urls;
            _requestRepository = requestRepository;
            _selfServiceValidation = selfServiceValidation;
            _configuration = configuration;
            _userCacheService = userCacheService;
            _oracleRepository = oracleRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
        }

        public async Task<ServiceOutput> AddAdminDashboardRequestAsync(AddAdminDashboardRequestListDto model, string userEmail, Language languageCode)
        {
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            var request = _mapper.Map<AdminDashboardRequestList>(model);
            request.EmployeeName = createdUserDetails.Name;
            request.CreatedDate = DateTime.Now;
            request.EmployeeName = createdUserDetails.Name;
            request.CreatedByUserId = createdUserDetails?.UserProfileInfoAd?.MailNickname;
            request.CreatedByEmail = createdUserDetails?.Mail;
            request.CreatedByNameEn = createdUserDetails?.NameEn;
            request.CreatedByNameAr = createdUserDetails?.GivenName;
            request.Gender = createdUserDetails?.UserProfileInfoErp?.data.genericProfile?.personalInfo?.gender;
            request.JobDegree = model.Grade;
            request.JobNumber = createdUserDetails?.EmployeeId.ToString();
            request.ContractType = ((bool)createdUserDetails?.UserProfileInfoErp?.data.genericProfile?.jobInfo?.isFulltimeEmployee)?"FullTime":"PartTime";
            request.ResidenceNumber = createdUserDetails?.UserProfileInfoErp?.data.genericProfile?.personalInfo?.nationalId;

            await _adminDashboardRequestRepository.AddAsync(request);

            var affectedRows = await _unitOfWork.CommitAsync();

            if (affectedRows <= 0)
                throw new YouxelException("Error Adding Transfer Request For Special Circumstances");
            var requestEntity = await _requestRepository.GetAsync(x => x.RequestOrder == request.RequestOrder);
            if (requestEntity.StatusId != null&& requestEntity.RequestPendingOnId!=null)
            {
                request.RequestPendingOnId = requestEntity.RequestPendingOnId;
                request.StatusId = requestEntity.StatusId;
                await _adminDashboardRequestRepository.UpdateAsync(request);
               await _unitOfWork.CommitAsync();
            }

            var addSpecialCircumstancesTransferRequestDto = _mapper.Map<AddSpecialCircumstancesTransferRequestDto>(request);
            addSpecialCircumstancesTransferRequestDto.ServiceId =
                (await _requestRepository.GetAsync(r => r.Id == request.RequestId)).ServiceId;
            addSpecialCircumstancesTransferRequestDto.Email= createdUserDetails?.Mail;
            var result = await _oracleRepository.AddSpecialCircumstancesTransferRequest(addSpecialCircumstancesTransferRequestDto);
            return GetResponse(true, "SUCCESS_09");
        }

        public async Task<ServiceOutput> EditAdminDashboardRequestAsync(EditAdminDashboardRequestListDto model)
        {
            var transferRequest = await _adminDashboardRequestRepository.GetAsync(r => r.RequestId == model.RequestId);
            if (transferRequest is null)
                throw new YouxelException("Transfer Request For Special Circumstances Not Found!");

            var request = _mapper.Map<AdminDashboardRequestList>(model);
            request.Id = transferRequest.Id;
            request.ModifiedDate = DateTime.Now;
            await _adminDashboardRequestRepository.UpdateAsync(request);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Updating Transfer Request For Special Circumstances");
            var addSpecialCircumstancesTransferRequestDto = _mapper.Map<AddSpecialCircumstancesTransferRequestDto>(request);
            addSpecialCircumstancesTransferRequestDto.ServiceId =
                (await _requestRepository.GetAsync(r => r.Id == request.RequestId)).ServiceId;
            //addSpecialCircumstancesTransferRequestDto.Email = createdUserDetails?.Mail;
            //addSpecialCircumstancesTransferRequestDto.Gender = createdUserDetails?.UserProfileCustomInfoERP?.data.genericProfile?.employeePersonalInfo?.gender;
            //addSpecialCircumstancesTransferRequestDto.JobDegree = createdUserDetails?.UserProfileCustomInfoERP?.data.genericProfile?.employeeJobInformation?.degree.ToString();
            //addSpecialCircumstancesTransferRequestDto.JobNumber = createdUserDetails?.UserProfileCustomInfoERP?.data.genericProfile?.employeeJobInformation?.jobNumber.ToString();
            //addSpecialCircumstancesTransferRequestDto.ContractType = createdUserDetails?.UserProfileCustomInfoERP?.data.genericProfile?.employeeJobInformation?.employeeType;

            var result = await _oracleRepository.AdminDashboardUpdateRequest(addSpecialCircumstancesTransferRequestDto);

            return GetResponse(true, "SUCCESS_09");
        }

        public async Task<ServiceOutput> GetAllRequestItems(AdminDashboardRequestPaginationFilterDto model)
        {
            var (totalCount, data) = await _adminDashboardRequestRepository.GetAllPagedAsync(model);
            var result = (from q in data
                          select new GetAdminDashboardDtoRequestListDto
                          {
                              Id = q.Id,
                              RequestId = q.Request.Id,
                              RequestOrder = q.RequestOrder ?? q.Request.RequestOrder,
                              CurrentSectorName = q.CurrentSectorName,
                              NewSectorName = q.NewSectorName,
                              JobTitle = q.JobTitle ?? (_language == Language.Ar ? q.Request.CreatedByJobTitleAr : q.Request.CreatedByJobTitleEn),
                              EmployeeName = q.EmployeeName,
                              CurrentLocationName = q.CurrentLocationName,
                              NewLocationName = q.NewLocationName,
                              SpecialCaseTypeName = q.SpecialCaseTypeName,
                              MedicalRiskStatusName = q.MedicalRiskStatusName,
                              CaseDescription = q.CaseDescription,
                              EnStatus = q.Request.Status.NameEn,
                              ArStatus = q.Request.Status.NameAr,
                              StatusCode = q.Request.Status.StatusCode,
                          }).ToList();

            return GetPaginatedResponse(result, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
        }
        public async Task<ServiceOutput> GetAllRequestItemsGoverner(AdminDashboardGovernorRequestPaginationFilterDto model)
        {
            try
            {
                var (totalCount, result) = await _adminDashboardRequestRepository.GetAllPagedAsyncForGovernor(model);
                var governerDashboardRequests = (from q in result
                                                 select new GetGovernerDashboardRequestListDto
                                                 {
                                                     Id = q.Id,
                                                     RequestId = q.Request.Id,
                                                     RequestOrder = q.RequestOrder ?? q.Request.RequestOrder,
                                                     CurrentSectorName = q.CurrentSectorName,
                                                     NewSectorName = q.NewSectorName,
                                                     JobTitle = q.JobTitle ?? (_language == Language.Ar ? q.Request.CreatedByJobTitleAr : q.Request.CreatedByJobTitleEn),
                                                     EmployeeName = q.EmployeeName,
                                                     CurrentLocationName = q.CurrentLocationName,
                                                     NewLocationName = q.NewLocationName,
                                                     SpecialCaseTypeName = q.SpecialCaseTypeName,
                                                     MedicalRiskStatusName = q.MedicalRiskStatusName,
                                                     CaseDescription = q.CaseDescription,
                                                     EnStatus = q.Request.Status.NameEn,
                                                     ArStatus = q.Request.Status.NameAr,
                                                     StatusCode = q.Request.Status.StatusCode,
                                                     RoleRejection = q.Request.StatusId == (int)Domain.Enum.Status.Rejected ?
                                                        _language == Language.En ? q.RequestPendingOn?.NameEn : q.RequestPendingOn?.NameAr : null
                                                 }).ToList();

                //need to be separate api
                var query = await _adminDashboardRequestRepository.GetAllAsync();
                var data = new GetGovernerRequestsDto
                {
                    GovernerDashboardRequestLists = governerDashboardRequests,
                    AllRequestsCount = query.Count(),
                    PendingRequestsCount = query.Where(r => r.Request?.RequestPendingOn?.PendingOnCode == PendingOn.Governor).Count(),
                    CompeletedRequestsCount = query.Where(r => r.Request?.StatusId == (int)Domain.Enum.Status.Completed).Count(),
                    RejectedRequestsCount = query.Where(r => r.Request?.StatusId == (int)Domain.Enum.Status.Rejected).Count(),
                };
                return GetPaginatedResponse(data, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / model.Take)));
            }
            catch (Exception ex)
            {
                return GetPaginatedResponse(null, 0, 0);
            }
        }
        public async Task<ServiceOutput> GetStatistics()
        {
            var query = await _adminDashboardRequestRepository.GetAllAsync();
            var data = new GetAdminDashboardStatisticsDto
            {
                AllRequests = query.Count(),
                SocialRequests = query.Where(r => r.SpecialCaseTypeKey == CondSpecialCaseType.Social).Count(),
                MedicalLowRiskRequests = query.Where(r => r.SpecialCaseTypeKey == CondSpecialCaseType.Medical && r.MedicalRiskStatusCode == MedicalRiskStatus.LowRisk).Count(),
                MedicalHighRiskRequests = query.Where(r => r.SpecialCaseTypeKey == CondSpecialCaseType.Medical && r.MedicalRiskStatusCode == MedicalRiskStatus.HighRisk).Count(),
            };

            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetStatisticsForGovernor()
        {
            var query = await _adminDashboardRequestRepository.GetAllAsyncForGovernor();
            var data = new GetAdminDashboardStatisticsDto
            {
                AllRequests = query.Count(),
                SocialRequests = query.Where(r => r.SpecialCaseTypeKey == CondSpecialCaseType.Social).Count(),
                MedicalLowRiskRequests = query.Where(r => r.SpecialCaseTypeKey == CondSpecialCaseType.Medical && r.MedicalRiskStatusCode == MedicalRiskStatus.LowRisk).Count(),
                MedicalHighRiskRequests = query.Where(r => r.SpecialCaseTypeKey == CondSpecialCaseType.Medical && r.MedicalRiskStatusCode == MedicalRiskStatus.HighRisk).Count(),
            };

            return GetResponse(data);
        }
        public async Task<ServiceOutput> ExportRequestsForAdminDashboard(AdminDashboardRequestFilterDto filter)
        {
            try
            {
                var result = await _adminDashboardRequestRepository.GetAllAsyncWithFilter(filter);

                List<GovExcelExportDto> Requests = new List<GovExcelExportDto>();
                if (result != null && result.Any())
                {
                    // need to refactor code

                    foreach (var item in result)
                    {

                        var ExportDto = _mapper.Map<GovExcelExportDto>(item);

                        ExportDto.StatusEn = item.Request.Status.NameEn;
                        ExportDto.StatusAr = item.Request.Status.NameAr;
                        ExportDto.PendingOnAr = item.Request.RequestPendingOn.NameAr;
                        ExportDto.PendingOnEn = item.Request.RequestPendingOn.NameEn;
                        ExportDto.Email = item.Request.CreatedByEmail;

                        var orderTask = item.Request.Tasks.OrderByDescending(x => x.CreatedDate);
                        var mobility = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityTeam);
                        if (mobility != null)
                        {
                            ExportDto.ActionMobilityAr = mobility.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionMobilityEn = mobility?.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionMobilityNote = mobility?.Comment;
                            ExportDto.ActionMobilityDate = mobility?.CompletionDate;
                        }

                        var Medical = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSMedicalInsurance);
                        if (Medical != null)
                        {
                            var data = JsonConvert.DeserializeObject<InitiateRequestDtoRoot>(Medical.TaskSubmittedRowDataJson);
                            ExportDto.ActionMedicalAr = Medical.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionMedicalEn = Medical.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionMedicalNote = Medical.Comment;
                            ExportDto.ActionMedicalDate = Medical.CompletionDate;
                            ExportDto.MedicalRecommendation = data.Payload.Any() && data.Payload.FirstOrDefault(x => x.name == "new_Recommendation").value.Any() ?
                                                                data.Payload.FirstOrDefault(x => x.name == "new_Recommendation")?.value[0] : "";

                        }

                        var SpecialCircumstances = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSSpecialCircumstancesGroup);
                        if (SpecialCircumstances != null)
                        {
                            ExportDto.ActionSpecialCircumstancesAr = SpecialCircumstances.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionSpecialCircumstancesEn = SpecialCircumstances.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionSpecialCircumstancesDate = SpecialCircumstances.CompletionDate;
                            ExportDto.ActionSpecialCircumstancesNote = SpecialCircumstances.Comment;
                            //  ExportDto.Score = 0;
                        }

                        var HRBusinessPartner = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner);
                        if (HRBusinessPartner != null)
                        {
                            var data = JsonConvert.DeserializeObject<InitiateRequestDtoRoot>(HRBusinessPartner.TaskSubmittedRowDataJson);
                            ExportDto.ActionHRBusinessPartnerAr = HRBusinessPartner.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionHRBusinessPartnerEn = HRBusinessPartner.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionHRBusinessPartnerDate = HRBusinessPartner.CompletionDate;
                            ExportDto.ActionHRBusinessPartnerNote = HRBusinessPartner.Comment;
                            ExportDto.ActionHRBusinessPartnerDataEnter = data.Payload.Any() ? PrepareForm(data) : "";
                            //ExportDto.ActionHRBusinessPartnerDataEnter = data.Payload.Any() ? string.Join(Environment.NewLine, data.Payload.Select(x =>
                            //{
                            //    var nameprop = x.name;
                            //    return string.Join(Environment.NewLine, new Dictionary<string, string>
                            //             {
                            //  { nameprop, x.value.Any() ? string.Join(",", x.value) : "" }
                            //              });
                            //})) : "";
                            //JsonConvert.DeserializeObject<object>(HRBusinessPartner.TaskSubmittedRowDataJson).ToString();



                        }


                        var Compensation = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation);
                        if (Compensation != null)
                        {
                            ExportDto.ActionCompensationAr = Compensation.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionCompensationEn = Compensation.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionCompensationDate = Compensation.CompletionDate;
                            ExportDto.ActionCompensationNote = Compensation.Comment;
                        }



                        var Payroll = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSPayroll);
                        if (Payroll != null)
                        {

                            ExportDto.ActionPayrollAr = Payroll.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionPayrollEn = Payroll.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionPayrollDate = Payroll.CompletionDate;
                            ExportDto.ActionPayrollNote = Payroll.Comment;
                        }


                        var MobilityDirector = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector);
                        if (MobilityDirector != null)
                        {

                            ExportDto.ActionMobilityDirectorAr = MobilityDirector.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionMobilityDirectorEn = MobilityDirector.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionMobilityDirectorDate = MobilityDirector.CompletionDate;
                            ExportDto.ActionMobilityDirectorNote = MobilityDirector.Comment;


                        }


                        var GMTalentManagement = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance);
                        if (GMTalentManagement != null)
                        {
                            ExportDto.ActionGMTalentManagementAr = GMTalentManagement.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionGMTalentManagementEn = GMTalentManagement.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionGMTalentManagementNote = GMTalentManagement.Comment;
                            ExportDto.ActionGMTalentManagementDate = GMTalentManagement.CompletionDate;
                        }


                        var DeputyGovernor = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR);
                        if (DeputyGovernor != null)
                        {
                            ExportDto.ActionDeputyGovernorHRAr = DeputyGovernor.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionDeputyGovernorHREn = DeputyGovernor.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionDeputyGovernorHRDate = DeputyGovernor.CompletionDate;
                            ExportDto.ActionDeputyGovernorHRNote = DeputyGovernor.Comment;
                        }


                        var Gaverner = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.Governor);
                        if (Gaverner != null)
                        {
                            ExportDto.ActionGavernerAr = Gaverner.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionGavernerEn = Gaverner.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionGavernerDate = Gaverner.CompletionDate;
                            ExportDto.ActionGavernerNote = Gaverner.Comment;
                        }




                        Requests.Add(ExportDto);




                    }

                    return GetResponse(Requests);
                }
                return GetResponse(null, "SUCCESS_14");
            }
            catch (Exception ex)
            {
                throw;
            }

            //var data = _mapper.Map<IEnumerable<AdminDashboardRequestList>, IEnumerable<ExcelAdminDashboardDto>>(query);
            //    return GetResponse(data);
            //}
           
        }
        public async Task<ServiceOutput> GovExcelExportWithFilter(AdminDashboardGovernorRequestFilterDto filter)
        {
            try
            {
                var result = await _adminDashboardRequestRepository.GetAllAsyncWithFilterForGovernor(filter);
                //var governerDashboardRequests = (from q in result
                //                                 select new GovExcelExportDto
                //                                 {
                //                                     RequestOrder = q.RequestOrder,
                //                                     CurrentSectorName = q.CurrentSectorName,
                //                                     NewSectorName = q.NewSectorName,
                //                                     EmployeeName = q.EmployeeName,
                //                                     JobTitle = q.JobTitle,
                //                                     CurrentLocationName = q.CurrentLocationName,
                //                                     NewLocationName = q.NewLocationName,
                //                                     SpecialCaseTypeName = q.SpecialCaseTypeName,
                //                                     SpecialCaseCategoryName = q.SpecialCaseCategoryName,
                //                                     MedicalRiskStatusName = q.MedicalRiskStatusName,
                //                                     CaseDescription = q.CaseDescription,
                //                                     ArStatus = q.Request.Status.NameAr,
                //                                     EnStatus = q.Request.Status.NameEn,
                //                                     StatusCode = q.Request.Status.StatusCode,
                //                                 }).ToList();

                List<GovExcelExportDto> Requests = new List<GovExcelExportDto>();
                if (result != null && result.Any())
                {
                    // need to refactor code
                   
                    foreach (var item in result)
                    {
                        
                      var ExportDto = _mapper.Map<GovExcelExportDto>(item);
                        
                        ExportDto.StatusEn = item.Request.Status.NameEn;
                        ExportDto.StatusAr = item.Request.Status.NameAr;
                        ExportDto.PendingOnAr = item.Request.RequestPendingOn.NameAr;
                        ExportDto.PendingOnEn = item.Request.RequestPendingOn.NameEn;
                        ExportDto.Email = item.Request.CreatedByEmail;

                        var orderTask = item.Request.Tasks.OrderByDescending(x => x.CreatedDate);
                        var mobility = orderTask.FirstOrDefault(x => x.RequestPendingOn!=null&& x.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityTeam);
                        if (mobility != null)
                        {
                            ExportDto.ActionMobilityAr = mobility.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionMobilityEn = mobility?.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionMobilityNote = mobility?.Comment;
                            ExportDto.ActionMobilityDate = mobility?.CompletionDate;
                        }
                        
                        var Medical = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSMedicalInsurance);
                        if (Medical != null)
                        {
                            var data = JsonConvert.DeserializeObject<InitiateRequestDtoRoot>(Medical.TaskSubmittedRowDataJson);
                            ExportDto.ActionMedicalAr = Medical.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionMedicalEn = Medical.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionMedicalNote = Medical.Comment;
                            ExportDto.ActionMedicalDate = Medical.CompletionDate;
                            ExportDto.MedicalRecommendation = data.Payload.Any() && data.Payload.FirstOrDefault(x => x.name == "new_Recommendation").value.Any() ?
                                                                data.Payload.FirstOrDefault(x => x.name == "new_Recommendation")?.value[0] : "";

                        }

                        var SpecialCircumstances = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSSpecialCircumstancesGroup);
                        if (SpecialCircumstances != null)
                        {
                            ExportDto.ActionSpecialCircumstancesAr = SpecialCircumstances.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionSpecialCircumstancesEn = SpecialCircumstances.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionSpecialCircumstancesDate = SpecialCircumstances.CompletionDate;
                            ExportDto.ActionSpecialCircumstancesNote = SpecialCircumstances.Comment;
                            //  ExportDto.Score = 0;
                        }

                        var HRBusinessPartner = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSHRBusinessPartner);
                        if (HRBusinessPartner != null)
                        {
                            var data = JsonConvert.DeserializeObject<InitiateRequestDtoRoot>(HRBusinessPartner.TaskSubmittedRowDataJson);
                            ExportDto.ActionHRBusinessPartnerAr = HRBusinessPartner.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionHRBusinessPartnerEn = HRBusinessPartner.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionHRBusinessPartnerDate = HRBusinessPartner.CompletionDate;
                            ExportDto.ActionHRBusinessPartnerNote = HRBusinessPartner.Comment;
                            ExportDto.ActionHRBusinessPartnerDataEnter = data.Payload.Any() ? PrepareForm(data) : "";
                            //ExportDto.ActionHRBusinessPartnerDataEnter = data.Payload.Any() ? string.Join(Environment.NewLine, data.Payload.Select(x =>
                            //{
                            //    var nameprop = x.name;
                            //    return string.Join(Environment.NewLine, new Dictionary<string, string>
                            //             {
                            //  { nameprop, x.value.Any() ? string.Join(",", x.value) : "" }
                            //              });
                            //})) : "";
                            //JsonConvert.DeserializeObject<object>(HRBusinessPartner.TaskSubmittedRowDataJson).ToString();



                        }


                        var Compensation = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSCompensation);
                        if (Compensation != null)
                        {
                            ExportDto.ActionCompensationAr = Compensation.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionCompensationEn = Compensation.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionCompensationDate = Compensation.CompletionDate;
                            ExportDto.ActionCompensationNote = Compensation.Comment;
                        }



                        var Payroll = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSPayroll);
                        if (Payroll != null)
                        {

                            ExportDto.ActionPayrollAr = Payroll.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionPayrollEn = Payroll.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionPayrollDate = Payroll.CompletionDate;
                        ExportDto.ActionPayrollNote = Payroll.Comment;
                            }


                        var MobilityDirector = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSMobilityDirector);
                        if (MobilityDirector != null)
                        {

                            ExportDto.ActionMobilityDirectorAr = MobilityDirector.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionMobilityDirectorEn = MobilityDirector.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionMobilityDirectorDate = MobilityDirector.CompletionDate;
                            ExportDto.ActionMobilityDirectorNote = MobilityDirector.Comment;
                           

                        }


                        var GMTalentManagement = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSGMTalentManagementAndPerformance);
                        if (GMTalentManagement != null)
                        {
                            ExportDto.ActionGMTalentManagementAr = GMTalentManagement.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionGMTalentManagementEn = GMTalentManagement.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionGMTalentManagementNote = GMTalentManagement.Comment;
                           ExportDto.ActionGMTalentManagementDate = GMTalentManagement.CompletionDate;
}


                        var DeputyGovernor = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.EMSDeputyGovernorHR);
                        if (DeputyGovernor != null)
                        {
                            ExportDto.ActionDeputyGovernorHRAr = DeputyGovernor.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionDeputyGovernorHREn = DeputyGovernor.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionDeputyGovernorHRDate = DeputyGovernor.CompletionDate;
                            ExportDto.ActionDeputyGovernorHRNote = DeputyGovernor.Comment;
                           }


                        var Gaverner = orderTask.FirstOrDefault(x => x.RequestPendingOn != null && x.RequestPendingOn.PendingOnCode == PendingOn.Governor);
                        if (Gaverner != null)
                        {
                            ExportDto.ActionGavernerAr = Gaverner.TakenAction?.ActionTakenLabelAr;
                            ExportDto.ActionGavernerEn = Gaverner.TakenAction?.ActionTakenLabelEn;
                            ExportDto.ActionGavernerDate = Gaverner.CompletionDate;
                            ExportDto.ActionGavernerNote = Gaverner.Comment;
}




                        Requests.Add(ExportDto);



                     
                    }

                    return GetResponse(Requests);
                }
                return GetResponse(null, "SUCCESS_14");
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public async Task<ServiceOutput> UpdateScoreForAdminDashboardRequestAsync(UpdateScoreForSpecialCircumstancesTransferRequestDto dto)
        {
            var transferRequest = await _adminDashboardRequestRepository.GetAsync(r => r.RequestOrder == dto.RequestOrder);
            if (transferRequest is null)
                throw new YouxelException("Transfer Request For Special Circumstances Not Found!");

            transferRequest.Score = dto.Score;
            await _adminDashboardRequestRepository.UpdateAsync(transferRequest);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Updating Transfer Request For Special Circumstances");

            var result = await _oracleRepository.UpdateScoreForSpecialCircumstancesTransferRequest(dto);
            if(!result)
                throw new YouxelException("Error Updating Transfer Request For Special Circumstances");

            return GetResponse(true);
        }
        #region Helper

        private string PrepareForm(InitiateRequestDtoRoot payload)
        {
            var formDtos = payload.Payload.Select(x => new FormDto
            {
                Name = x.name,
                Values = x.value,
                MultipleValue = x.multipleValue
            }).ToList();
            //dynamic formDto = new ExpandoObject();
            //var dictionary = (IDictionary<string, dynamic>)formDto;
            string strpayload = "";
            foreach (var item in formDtos.Where(item => item.Values.Any()))
            {
                if (item.Name == "new_Vacant" || item.Name == "location" || item.Name == "sector" || item.Name == "generalDepartment" || item.Name == "department")
                {
                    dynamic data = item.Values.FirstOrDefault();
                    strpayload += item.Name + ":" + data.text.ToString() + ",";
                }
                //if is single value and value is optional => ""
                else if (item.Name != "isFutureManagerLocationValid" && item.Name != "isVacantPositionIdValid")
                {

                    strpayload += item.Name + ":" + item.Values.FirstOrDefault() + ",";
                }
            }




            return strpayload;
        }
        #endregion
    }
}
