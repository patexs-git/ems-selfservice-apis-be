using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.Surveys;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.NotificationRepository;
using SelfService.Integration.Repositories.NotificationRepository.Dto;
using SelfService.Integration.Repositories.SurveyRepository;
using SelfService.Integration.Repositories.SurveyRepository.Dto;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.SurveysService.Dto;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.Services.SurveysService
{
    public class SurveysService : ServiceResponse, ISurveysService
    {
        #region Private Fields

        private readonly IMapper _mapper;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly IIRequestRepository _requestRepository;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly ISurveysRepository _surveyRepo;
        private readonly ISurveysFormRepo _surveysFormRepo;
        private readonly IUnitOfWork _uow;
        private readonly IUserCacheService _userCacheService;
        private readonly IConfiguration _configuration;
        private readonly INotificationRepository _notificationRepository;
        private readonly ISurveyRepository _surveyRepository;

        #endregion
        public SurveysService(IConfiguration configuration, ISelfServiceValidation selfServiceValidation,
            IUserCacheService cacheService, IMapper mapper, MicroServicesUrls microServicesUrls,
            IUnitOfWork uow, INotificationRepository notificationRepository, ISurveyRepository surveyRepository)
        {
            _userCacheService = cacheService;
            _mapper = mapper;
            _uow = uow;
            _configuration = configuration;
            _microServicesUrls = microServicesUrls;
            _selfServiceValidation = selfServiceValidation;
            _notificationRepository = notificationRepository;
            _surveysFormRepo = _uow.GetRepository<ISurveysFormRepo>();
            _surveyRepo = _uow.GetRepository<ISurveysRepository>();
            _requestRepository = _uow.GetRepository<IIRequestRepository>();
            _surveyRepository = surveyRepository;
        }

       


        #region Public Methods

        public async Task<ServiceOutput> CreateSurvey(string requestId)
        {
            var request = await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestId,
                include: src => src.Include(s => s.Service));
            if (request == null) throw new EntityNotFoundException(requestId);
            var requestSurvey = await _surveyRepo.FirstOrDefaultAsync(c => c.RequestOrder == requestId);
            if (requestSurvey != null) return GetResponse(null, "ERR_INT_07", false);
            var surveyForm = await _surveysFormRepo.GetAllAsync();
            var survey = _mapper.Map<Surveys>(request);
            survey.ExpiryDate = DateTime.UtcNow.AddDays(Convert.ToInt32(_configuration["SurveyExpiryDays"]));
            survey.SurveyFormId = surveyForm.FirstOrDefault()?.Id;
            survey.SurveyNumber = _surveyRepo.GetNextSequenceValue("SurveyNumber");
            survey.SurveyId = "SAV-" + survey.SurveyNumber;
            survey.StatusId = 1;
            var roleEntity = await _surveyRepo.AddAsync(survey);
            await _uow.CommitAsync();

            var createdUserDetails = await _userCacheService.RestoreUserFromCache(request?.CreatedByEmail, Language.En);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdUserDetails);

            var sendSurveyMailRequest = new SendSurveyMailRequest
            {
                Email = survey.SendToEmail,
                Subject = $"Service Evaluation {request?.Service.NameEn}  - تقييم مدى رضائك عن خدمة {request?.Service?.NameAr}",
                TemplateCode = "EmailSurvey",
                Url = _configuration["SurveyUrls:FESurveyUrl"] + "/" + survey.Id,
                RequestOrder = request.RequestOrder,
                FirstNameEn = userProfileDetails?.UserERP?.FullNameEN,
                FirstNameAr = userProfileDetails?.UserERP?.FullNameAR
            };                                   
            var response = _notificationRepository.SendSurveyMail(sendSurveyMailRequest);
            return GetResponse(survey.IsSent);
        }

        public async Task<ServiceOutput> SurveyById(Guid surveyId, Language language)
        {
            var survey = await _surveyRepo.FirstOrDefaultAsync(c => c.Id == surveyId,
                include: a => a.Include(r => r.Request).ThenInclude(s => s.Status));
            if (survey == null) return GetResponse(null, "ERR_Internal_14", false);
            if (await IsExpiredSurvey(survey))
            {
                var expiredDto = new SurveyDetailsObject
                {
                    Form = null,
                    NotAllowedReason = 1
                };
                survey.StatusId = 2;
                await _surveyRepo.UpdateAsync(survey);
                await _uow.CommitAsync();
                return GetResponse(expiredDto);
            }

            if (survey.IsSubmitted)
            {
                var submittedDto = new SurveyDetailsObject
                {
                    Form = null,
                    NotAllowedReason = 2
                };
                survey.StatusId = 3;
                await _surveyRepo.UpdateAsync(survey);
                await _uow.CommitAsync();
                return GetResponse(submittedDto);
            }

            var result = new SurveyDetails
            {
                RequestOrder = survey.RequestOrder,
                TicketId = survey.Request.ItRequestId,
                RequestId = survey.RequestId,
                ServiceName = language == Language.En ? survey.ServiceNameEn : survey.ServiceNameAr,
                SurveyID = survey.Id,
                SurveyForm = JsonConvert.DeserializeObject(await GetSurveyForm(survey.SurveyFormId, language)),
                IsRejectedRequest = survey.Request.Status.ParentId != null &&
                                    survey.Request.Status.ParentId.Value == Convert.ToInt32(StatusParent.Rejected)
            };
            var dto = new SurveyDetailsObject
            {
                Form = result,
                NotAllowedReason = 0
            };
            return GetResponse(dto);
        }

        public async Task<ServiceOutput> SubmitSurvey(SubmitDto surveyDto)
        {
            var surveyRequest = new SurveyRequestDto();
            var validate =
                await _selfServiceValidation.SurveyValidation(surveyDto.SurveyId, surveyDto.RequestId);
            if (!validate) return GetResponse(false, "ERR_Internal_12", false);
            var survey = await _surveyRepo.GetAsync(s => s.Id == surveyDto.SurveyId);
            if (survey == null) return GetResponse(null, "ERR_Internal_14", false);
            switch (survey.StatusId)
            {
                case 3:
                    return GetResponse(null, "ERR_Internal_17", false);
                case 2:
                    return GetResponse(null, "ERR_Internal_18", false);
            }

            foreach (var item in surveyDto.Questions.Questions)
                if (item.ratingForService)
                    survey.GaztSurveyValue = Convert.ToInt32(item.value);
                else
                    surveyRequest.comment = item.value;

            survey.SubmittedSurveyEn = JsonConvert.SerializeObject(surveyDto.Questions);
            survey.SubmittedSurveyAr = JsonConvert.SerializeObject(surveyDto.Questions);
            survey.IsSubmitted = true;
            survey.StatusId = 3;
            await _surveyRepo.UpdateAsync(survey);
            await _uow.CommitAsync();
            if (string.IsNullOrEmpty(surveyDto.TicketId)) return GetResponse(true);
            surveyRequest.requestNumber = surveyDto.TicketId;
            switch (survey.GaztSurveyValue)
            {
                case 1:
                case 2:
                    surveyRequest.satisfaction = "verySatisfied";
                    break;
                case 4:
                case 5:
                    surveyRequest.satisfaction = "unsatisfied";
                    break;
                default:
                    surveyRequest.satisfaction = "satisfied";
                    break;
            }
                

            await _surveyRepository.SubmitSurvey(surveyRequest);
            return GetResponse(true);
        }

        /// <summary>
        ///     Use when survey status "Submitted"
        /// </summary>
        /// <param name="surveyId"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> SurveyDetails(Guid surveyId, Language languageCode)
        {
            var survey = await _surveyRepo.GetAsync(s => s.Id == surveyId);

            if (survey == null) return GetResponse(null, "ERR_Internal_14", false);
            if (!survey.IsSubmitted) return GetResponse(null, "ERR_Internal_19", false);
            if (survey.RequestId == null) return GetResponse(null, "ERR_Internal_10", false);
            var result = new SurveysDetails
            {
                SurveyNumber = survey.SurveyId,
                ServiceName = languageCode == Language.En ? survey.ServiceNameEn : survey.ServiceNameAr,
                CreatedDate = survey.CreatedDate,
                RequestOrder = survey.RequestOrder,
                SubmittedBy = new EmployeeData
                {
                    Name = languageCode == Language.En ? survey.SendToNameEn : survey.SendToNameAr,
                    Photo = _microServicesUrls.GetUserImageByMail + "/?userMail=" +
                            (survey.SendToEmail ?? survey.SendToNameEn)
                },
                SubmittedForm = languageCode == Language.En
                    ? JsonConvert.DeserializeObject(survey.SubmittedSurveyEn)
                    : JsonConvert.DeserializeObject(survey.SubmittedSurveyAr)
            };
            return GetResponse(result, "");
        }

        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<SurveyFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var query = await _surveyRepo.FindPagedAsync(PredicateBuilderFunction(filter.Filter), offset, limit,
                filter.OrderByValue, x => x.Include(s => s.Status).Include(r=>r.Request));
            var data = _mapper.Map<IEnumerable<Surveys>, IEnumerable<SurveyDto>>(query.Item2);
            foreach (var survey in data)
                survey.SendToPhoto = _microServicesUrls.GetUserImageByMail + "?userMail=" + survey.SendToEmail;
            return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double) query.Item1 / limit)));
        }

        public async Task<ServiceOutput> GetSurveySatisfactionStatisticsAsync(SurveyFilter filter)
        {
            var data = (await _surveyRepo.GetAllAsync(PredicateBuilderFunction(filter))).ToList();
            var submittedData = data.Where(survey => survey.IsSubmitted).ToList();

            var statisticsDto = new SurveyStatisticsDto
            {
                ExcellentServiceSatisfaction = new SurveyStatisticsCountsDto
                    {Id = "1", Count = submittedData.Count(r => r.GaztSurveyValue == 1).ToString()},
                GoodServiceSatisfaction = new SurveyStatisticsCountsDto
                    {Id = "2", Count = submittedData.Count(r => r.GaztSurveyValue == 2).ToString()},
                AverageServiceSatisfaction = new SurveyStatisticsCountsDto
                    {Id = "3", Count = submittedData.Count(r => r.GaztSurveyValue == 3).ToString()},
                PoorServiceSatisfaction = new SurveyStatisticsCountsDto
                    {Id = "4", Count = submittedData.Count(r => r.GaztSurveyValue == 4).ToString()},
                VeryPoorServiceSatisfaction = new SurveyStatisticsCountsDto
                    {Id = "5", Count = submittedData.Count(r => r.GaztSurveyValue == 5).ToString()},
                TotalCount = data.Count().ToString(),
                ActiveCount = data.Count(e => e.StatusId == 1).ToString(),
                ExpiredCount = data.Count(e => e.StatusId == 2).ToString(),
                SubmittedCount = data.Count(e => e.StatusId == 3).ToString(),
                SubmittedOverallSurveysCount = submittedData.Count().ToString()
            };
            return GetResponse(statisticsDto);
        }

        public async Task<ServiceOutput> DeleteSurvey(Guid surveyId)
        {
            var survey = await _surveyRepo.GetAsync(s => s.Id == surveyId);

            if (survey == null) return GetResponse(false);
            _surveyRepo.Delete(survey);
            await _uow.CommitAsync();
            return GetResponse(true);
        }

        #endregion

        #region Private Methods

        private static Expression<Func<Surveys, bool>> PredicateBuilderFunction(SurveyFilter filter)
        {
            var predicate = PredicateBuilder.New<Surveys>(true);

            if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
                predicate = predicate.And(b => b.Request.ServiceId == filter.ServiceId);
            if (filter?.From != null)
                predicate = predicate.And(e => e.CreatedDate.Value.Date >= filter.From.Value.Date);
            if (filter?.To != null) predicate = predicate.And(e => e.CreatedDate.Value.Date <= filter.To.Value.Date);
            if (filter?.RequestStatus != null) predicate = predicate.And(b => b.StatusId == filter.RequestStatus);
            if (filter?.ServiceSurveyValue != null)
                predicate = predicate.And(b => b.GaztSurveyValue == filter.ServiceSurveyValue);
            if (!string.IsNullOrEmpty(filter?.GrievanceType))
                predicate = predicate.And(b => b.Request.SubmittedRowDataJson.Contains("\"key\":\"" + filter.GrievanceType + "\""));

            return predicate;
        }

        private async Task<string> GetSurveyForm(Guid? formId, Language languageCode)
        {
            var result = languageCode == Language.En
                ? _surveysFormRepo.GetAsync(c => c.Id == formId).Result.FormEn
                : _surveysFormRepo.GetAsync(c => c.Id == formId).Result.FormAr;
            return result;
        }


        private async Task<bool> IsExpiredSurvey(Surveys survey)
        {
            if (DateTime.Compare(survey.ExpiryDate, DateTime.UtcNow) > 0) return false;

            return DateTime.Compare(survey.ExpiryDate, DateTime.UtcNow) != 0;
        }

        private async Task<CacheEmployeeDto> GetEmployeeData(string userEmail, Language languageCode)
        {
            var userDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            var requestEmployeeDto = _mapper.Map<CacheEmployeeDto>(userDetails);
            return requestEmployeeDto;
        }

        #endregion
    }
}