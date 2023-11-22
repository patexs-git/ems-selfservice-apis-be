using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Extensions.Logging;
using SelfService.Domain.Abstraction;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Services.Services.DependentService.Dto;
using SelfService.Integration.Repositories.DependentsIntegrationRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using SelfService.Domain.DTO.UserDetails;
using Youxel.Dtos;
using SelfService.Services.Services.UserServices;
using System.Linq;

namespace SelfService.Services.Services.DependentService
{
    public class DependentService : ServiceResponse, IDependentService
    {
        private readonly IDependentRepository _dependentRepository;
        private readonly IDependentsIntegrationRepository _dependentsIntegrationRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IUserCacheService _userCacheService;

        public DependentService(IDependentRepository dependentRepository, IDependentsIntegrationRepository dependentsIntegrationRepository,
            IUnitOfWork unitOfWork, IMapper mapper, ILogger<DependentService> logger, IUserCacheService userCacheService)
        {
            _dependentRepository = dependentRepository;
            _dependentsIntegrationRepository = dependentsIntegrationRepository;
            _uow = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _userCacheService = userCacheService;
        }

        public async Task<ServiceOutput> GetDependents(string userEmail)
        {
            var employeeData = await GetEmployeeData(userEmail, 0);
            var respone = await _dependentsIntegrationRepository.GetDependants(employeeData.PersonId);
            return GetResponse(respone?.getDependentData?.dependents);
        }

        public async Task<ServiceOutput> GetDependentList(RelatedPersonIdExternalListDto relatedPersonIdExternalList, string userEmail)
        {
            var employeeData = await GetEmployeeData(userEmail, 0);
            var res = await _dependentsIntegrationRepository.GetDependants(employeeData.PersonId);
            if (res != null)
            {
                if (res?.getDependentData?.dependents?.Select(x => x.dependent.relatedPersonIdExternal)?.ToList()?.Count() != 0
                    && res?.getDependentData?.dependents?.Select(x => x.dependent.relatedPersonIdExternal)?.ToList()?.Count() != null)
                {
                    var respone = await _dependentRepository.GetDependentList(res.getDependentData.dependents.Select(x => x.dependent.relatedPersonIdExternal).ToList());
                    return GetResponse(respone);
                }
                else if (relatedPersonIdExternalList?.relatedPersonIdExternalList?.Count() != 0 &&
                    relatedPersonIdExternalList?.relatedPersonIdExternalList?.Count() != null)
                {
                    var respone = await _dependentRepository.GetDependentList(relatedPersonIdExternalList.relatedPersonIdExternalList);
                    return GetResponse(respone);
                }
                else
                    return GetResponse(null);
            }
            else if (relatedPersonIdExternalList?.relatedPersonIdExternalList?.Count() != 0 &&
                relatedPersonIdExternalList?.relatedPersonIdExternalList?.Count() != null)
            {
                var respone = await _dependentRepository.GetDependentList(relatedPersonIdExternalList.relatedPersonIdExternalList);
                return GetResponse(respone);
            }
            else
                return GetResponse(null);
        }

        public async Task<ServiceOutput> AddNewDependent(DependentDto dto)
        {
            var request = _mapper.Map<SelfService.Entities.Entities.Dependent>(dto);
            var respone = await _dependentRepository.AddNewDependent(request);
            return GetResponse(respone);
        }

        public async Task<ServiceOutput> UpdateDependent(DependentDto dto)
        {
            var request = _mapper.Map<SelfService.Entities.Entities.Dependent>(dto);
            var respone = await _dependentRepository.UpdateDependent(request);
            return GetResponse(respone);
        }

        public async Task<ServiceOutput> DeleteDependent(DependentDto dto)
        {
            var request = _mapper.Map<SelfService.Entities.Entities.Dependent>(dto);
            var respone = await _dependentRepository.DeleteDependent(request);
            return GetResponse(respone);
        }

        /// <summary>
        ///     Get Employee Data
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        private async Task<CacheEmployeeDto> GetEmployeeData(string userEmail, Language languageCode)
        {
            var fullProfile = await _userCacheService.RestoreUserFromCache(userEmail, languageCode);
            var requestEmployeeDto = new CacheEmployeeDto
            {
                BusinessGroup = "Business",
                CreatedByDepartmentNameAr =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByDepartmentNameEn =
                    fullProfile?.UserProfileInfoErp?.data?.genericProfile?.jobInfo?.department?.name,
                CreatedByEmail = String.IsNullOrEmpty(fullProfile?.Mail) ? userEmail : fullProfile.Mail,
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
                CreatedByEmpDomain = fullProfile?.Domain
            };
            return requestEmployeeDto;
        }
    }
}
