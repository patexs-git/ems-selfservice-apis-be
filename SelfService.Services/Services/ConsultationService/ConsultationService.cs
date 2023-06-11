using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.UserDetails;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.ConsultationService.Dto;
using SelfService.Services.Services.UserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;

namespace SelfService.Services.Services.ConsultationService
{
    public class ConsultationService : ServiceResponse, IConsultationService
    {
        private readonly IUserCacheService _userCacheService;
        private readonly IConsultationRepository _consultationRepository;
        private readonly IUnitOfWork _uow;
        private readonly IFileRepository _fileRepository;
        private readonly MicroServicesUrls _microServicesUrls;

        public ConsultationService(IUserCacheService userCacheService, IConsultationRepository consultationRepository, IUnitOfWork unitOfWork,
            IFileRepository fileRepository, MicroServicesUrls microServicesUrls)
        {
            _userCacheService = userCacheService;
            _consultationRepository = consultationRepository;
            _uow = unitOfWork;
            _fileRepository = fileRepository;
            _microServicesUrls = microServicesUrls;
        }

        /// <summary>
        ///     Add Consultation
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> AddConsultation(AddConsultationDto dto, string userEmail, Language languageCode)
        {
            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (createdUserDetails == null) { throw new Exception("Requester user is not found"); }

            var employeeData = GetEmployeeData(createdUserDetails);

            var consultation = new Consultation
            {
                RequestId = dto.RequestId,
                Question = dto.Question,
                QuestionAttachments = dto.QuestionAttachments,
                ConsultantEmail = dto.ConsultantEmail,
                AskedByNameEn = employeeData?.CreatedByNameEn,
                AskedByNameAr = employeeData?.CreatedByNameAr,
                AskedByJobTitleEn = employeeData?.CreatedByJobTitleEn,
                AskedByJobTitleAr = employeeData?.CreatedByJobTitleAr,
                AskedByDepartmentNameEn = employeeData?.CreatedByDepartmentNameEn,
                AskedByDepartmentNameAr = employeeData?.CreatedByDepartmentNameAr,
                AskedByPersonId = employeeData?.CreatedByPersonId,
                CreatedByUserId = Regex.GetUserId(employeeData?.CreatedByEmail),
            };
            await _consultationRepository.AddAsync(consultation);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Adding Consultation");

            return GetResponse(consultation.Id);
        }

        /// <summary>
        ///     Update Consultation
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> UpdateConsultation(UpdateConsultationDto dto, string userEmail, Language languageCode)
        {
            var consultation = await _consultationRepository.GetAsync(c => c.Id == dto.Id);
            if (consultation == null) throw new Exception("Consultation Not Found!");

            var createdUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            if (createdUserDetails == null) { throw new Exception("Requester user is not found"); }

            var employeeData = GetEmployeeData(createdUserDetails);

            consultation.Answer = dto.Answer;
            consultation.AnswerAttachments = dto.AnswerAttachments;
            consultation.AnswerDate = DateTime.UtcNow;
            consultation.AnsweredByNameEn = employeeData?.CreatedByNameEn;
            consultation.AnsweredByNameAr = employeeData?.CreatedByNameAr;
            consultation.AnsweredByJobTitleEn = employeeData?.CreatedByJobTitleEn;
            consultation.AnsweredByJobTitleAr = employeeData?.CreatedByJobTitleAr;
            consultation.AnsweredDepartmentNameEn = employeeData?.CreatedByDepartmentNameEn;
            consultation.AnsweredDepartmentNameAr = employeeData?.CreatedByDepartmentNameAr;
            consultation.AnsweredByPersonId = employeeData?.CreatedByPersonId;
            consultation.ModifiedByUserId = Regex.GetUserId(employeeData?.CreatedByEmail);

            await _consultationRepository.UpdateAsync(consultation);
            var affectedRows = await _uow.CommitAsync();
            if (affectedRows <= 0) throw new YouxelException("Error Updating Consultation");

            return GetResponse(true);
        }

        /// <summary>
        ///     Get Consultation
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetConsultation(Guid requestId, string userId)
        {
            var consultations = (await _consultationRepository.GetAllAsync(c => c.RequestId == requestId && c.CreatedByUserId == userId))
                .Select(c => new GetConsultationDto
                {
                    Id = c.Id,
                    RequestId = c.RequestId,
                    Question = c.Question,
                    QuestionAttachments = string.IsNullOrEmpty(c.QuestionAttachments) ? null : JsonConvert.DeserializeObject<List<AttachmentDto>>(c.QuestionAttachments),
                    Answer = c.Answer,
                    AnswerAttachments = string.IsNullOrEmpty(c.AnswerAttachments) ? null : JsonConvert.DeserializeObject<List<AttachmentDto>>(c.AnswerAttachments),
                    AnsweredByNameEn = c.AnsweredByNameEn,
                    AnsweredByNameAr = c.AnsweredByNameAr,
                    AnsweredByJobTitleEn = c.AnsweredByJobTitleEn,
                    AnsweredByJobTitleAr = c.AnsweredByJobTitleAr,
                    AnsweredDepartmentNameEn = c.AnsweredDepartmentNameEn,
                    AnsweredDepartmentNameAr = c.AnsweredDepartmentNameAr,
                    DaysRequested = (long?)(DateTime.UtcNow - c.QuestionDate).Value.TotalDays
                }).ToList();

            consultations.ForEach(async c =>
            {
                await GetAttachmentTokens(c.QuestionAttachments);
                await GetAttachmentTokens(c.AnswerAttachments);
            });

            return GetResponse(consultations);
        }

        #region Helper
        /// <summary>
        ///     Get Employee Data
        /// </summary>
        /// <param name="fullProfile"></param>
        /// <returns></returns>
        private CacheEmployeeDto GetEmployeeData(EmployeeInfoDto fullProfile)
        {
            //var requestEmployeeDto = _mapper.Map<CacheEmployeeDto>(userDetails);

            var requestEmployeeDto = new CacheEmployeeDto
            {
                BusinessGroup = "Business",
                CreatedByDepartmentNameAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByDepartmentNameEn =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByEmail = fullProfile?.Mail,
                CreatedByEmpId = fullProfile?.UserProfileInfoAd?.MailNickname,
                CreatedByEmployeeNumber = fullProfile?.EmployeeId,
                CreatedByJobTitleAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.position?.nameArabic,
                CreatedByJobTitleEn = fullProfile?.JobTitle,
                CreatedByNameAr = fullProfile?.GivenName,
                CreatedByNameEn = fullProfile?.NameEn,
                CreatedByPersonId = fullProfile?.PersonId,
                EmployeeCategory = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.employeeClass,
                IsErpUser = true,
                MobileNumber = fullProfile?.Phone,
                PersonId = fullProfile?.PersonId,
                PersonType = fullProfile?.UserProfileInfoAd?.UserType,
                UserId = fullProfile?.UserProfileInfoAd?.MailNickname,
                CreatedByEmpDomain = fullProfile?.Domain,
                FullNameAr = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nameArabic?.fullName,
                FullNameEn = fullProfile?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.name?.fullName
            };

            return requestEmployeeDto;
        }

        private async System.Threading.Tasks.Task GetAttachmentTokens(List<AttachmentDto> attachments)
        {
            if (attachments == null || !attachments.Any())
                return;
            var ids = attachments.Select(x => x.FileId ?? Guid.Empty).ToList();
            var tokens = await _fileRepository.GetTokens(ids);
            attachments.ForEach(e =>
            {
                var token = tokens.First(x => x.Id == e.FileId);
                e.Url = _microServicesUrls.DownloadFile + "/" + e.FileId + "?token=" + token.Token;
            });
        }

        #endregion
    }
}
