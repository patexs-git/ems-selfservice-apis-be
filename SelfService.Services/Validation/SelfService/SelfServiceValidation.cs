using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Youxel.Dtos;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTOS.VisibilityManagement;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Helpers;
using SelfService.Services.Services.UserServices;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using SelfService.Integration.Repositories.UserRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace SelfService.Services.Validation.SelfService
{
    public class SelfServiceValidation : ISelfServiceValidation
    {
        private readonly IServiceVisibilityManagementRepository _visibilityManagementRepository;
        private readonly IUserCacheService _userCacheService;
        private readonly ISystemConfigurationsRepository _systemConfigurationsRepository;
        private readonly IUserRepository _userRepository;
        private readonly IVisibilityRepository _visibilityRepository;
        private readonly ISurveysRepository _surveysRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IIRequestRepository _requestRepository;
        private readonly ITrainingBudgetRepository _trainingBudgetRepository;
        private readonly IConfiguration _configuration;

        public SelfServiceValidation(IUserCacheService userCacheService, IConfiguration configuration, IMapper mapper, IUserRepository userRepository, IUnitOfWork uow, IIRequestRepository requestRepository, ISystemConfigurationsRepository systemConfigurationsRepository, ITrainingBudgetRepository trainingBudgetRepository)
        {
            _uow = uow;
            _userRepository = userRepository;
            _visibilityManagementRepository = _uow.GetRepository<IServiceVisibilityManagementRepository>();
            _userCacheService = userCacheService;
            _visibilityRepository = _uow.GetRepository<IVisibilityRepository>();
            _mapper = mapper;
            _surveysRepository = _uow.GetRepository<ISurveysRepository>();
            _requestRepository = _uow.GetRepository<IIRequestRepository>();
            _systemConfigurationsRepository = systemConfigurationsRepository;
            _trainingBudgetRepository = trainingBudgetRepository;
            _configuration = configuration;
        }

        #region Public Methods

        public async Task<List<Service>> ValidateServicesVisibility(string email, Language language, params Service[] services)
        {
            var servicesList = new List<Service>();

            var dropdowns = (await _visibilityRepository.GetAllAsync(a => true)).Select(a => a.Id).ToList();

            var servicesIds = services.Select(x => x.Id);

            var userDto = new UserDataKeysDto();

            try
            {
                var userData = await _userCacheService.RestoreUserFromCache(email, language);

                userDto = _mapper.Map<UserDataKeysDto>(userData);

                userDto.ErpSystem = userData.PersonId != null ? "yes" : "no";
            }
            catch
            {
                userDto.ErpSystem = "no";
            }

            var serviceVisibilities = await _visibilityManagementRepository.GetAllAsync(x => servicesIds.Contains(x.ServiceId));

            var servicesHaveNoVisibility = services.Where(a => serviceVisibilities.All(b => b.ServiceId != a.Id)).ToList();

            servicesList.AddRange(servicesHaveNoVisibility);



            var listOfVisibility = new List<ServiceVisibilityManagement>();

            foreach (var visibilityGroupedByService in serviceVisibilities.GroupBy(a => a.ServiceId))
            {
                var groupedVisibilities = visibilityGroupedByService.ToList();

                var filteredService = groupedVisibilities;

                AddDefaultValues(groupedVisibilities, dropdowns);

                foreach (var visibilityCode in groupedVisibilities.GroupBy(a => a.VisibilityCode).ToList())
                {
                    filteredService = filteredService.Where(a => visibilityCode.Any(b =>
                       b.VisibilityValue.ToLower() == VisibilityStaticValues.VisibilityDefaultValue ||
                       b.VisibilityValue.ToLower() == userDto.BusinessGroupId?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.GenderCode?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.Grade?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.ErpSystem?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.Level?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.Nationality?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.PersonType?.ToLower() ||
                       b.VisibilityValue.ToLower() == userDto.EmployeeCategoryId?.ToLower())).ToList();
                }

                listOfVisibility.AddRange(filteredService);
            }

            var selectedServicesIds = listOfVisibility.Select(a => a.ServiceId).Distinct().ToList();

            servicesList.AddRange(services.Where(a => selectedServicesIds.Any(b => b == a.Id)).ToList());

            return servicesList;
        }

        public async Task<List<Service>> ValidateServicesVisibility(EmployeeInfoDto user, IEnumerable<Service> services)
        {
            bool allUserPropertiesAreNull = user.GetType().GetProperties().All(prop => prop.GetValue(user) == null || prop.Name == "IsActive");
            return GetServices().ToList();

            //************************************************************************************************************************************************
            //*********************************************************Private local Methods******************************************************************
            //************************************************************************************************************************************************
            IEnumerable<Service> GetServices()
            {
                if (!allUserPropertiesAreNull)
                {
                    foreach (var service in services)
                    {
                        var visibilityKeys = service.VisibilityManagements.ToList();
                        var isValid = ValidateService(service, user, visibilityKeys);
                        if (isValid)
                            yield return service;
                    }
                }
            }
        }

        private async Task<bool> CheckUserLevelIsTwoAsync(string employeeId)
        {
            var result = await _userRepository.GetEmployeesByLevel(2);
            return result == null ? false : result.Where(a => a.resolver.person == employeeId).Any();
        }

        public bool ValidateService(Service service, EmployeeInfoDto createdUserDetails, List<ServiceVisibilityManagement> visibilityKeys)
        {
            if (_configuration["EnvironmentSS:Environment"] == "Production")
            {
                if (service.Id.ToString().ToLower() == "E472F2E6-2B99-44DA-B0BF-6041D45BF6B0".ToLower())
                {
                    var Dates = _systemConfigurationsRepository.GetAll(a => a.Key == "HousingAllowanceFromDate" || a.Key == "HousingAllowanceToDate").ToList();
                    var FromDate = Dates.FirstOrDefault(a => a.Key == "HousingAllowanceFromDate")?.ValueEn;
                    var ToDate = Dates.FirstOrDefault(a => a.Key == "HousingAllowanceToDate")?.ValueEn;
                    if (!String.IsNullOrEmpty(FromDate) && !String.IsNullOrEmpty(ToDate))
                    {
                        if (DateTime.Now.Date >= DateTime.Parse(FromDate).Date && DateTime.Now.Date <= DateTime.Parse(ToDate).Date)
                        {

                            if (createdUserDetails != null)
                            {
                                var res = _requestRepository.Any(i => i.UserId.ToLower() == createdUserDetails.MailNickname.ToLower() &&
                                i.ServiceId.ToString().ToLower() == "E472F2E6-2B99-44DA-B0BF-6041D45BF6B0".ToLower() &&
                                !(i.StatusId == 5 || i.StatusId == 7 || i.StatusId == 10 || i.StatusId == 12)
                                ).Result;
                                if (res)
                                    return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }

                }
            }

            /* For training request service if employee not have budget return false */
            if (service.Id.ToString().ToLower() == "5968efb1-c2ab-4034-81ee-5838231f8b46".ToLower())
            {
                // check employee budget...
                var employeeBudget = _trainingBudgetRepository.GetEmployeeTrainingBudget(createdUserDetails?.MailNickname.ToLower()).Result;
                if (employeeBudget is null)
                    return false;
            }

            /* For Admin Access Request service and Service Account Access Request if user department not IT return false */
            if (service.Id.ToString().ToLower() == "a737e434-b92a-40a2-a0ea-08c2e2ab8eaa".ToLower() || service.Id.ToString().ToLower() == "5ea75b12-6c4d-4658-b1ac-2a363efd8786".ToLower())
            {
                if (_configuration["EnvironmentSS:Environment"] == "NonProduction")
                {
                    if (createdUserDetails?.MailNickname?.ToLower() != "diwandemod")
                        return false;
                }
                else
                {
                    if (createdUserDetails?.BusinessUnit != "IT & Digitization")
                        return false;
                }

            }
            //    if (service.Id.ToString().ToLower() == "E472F2E6-2B99-44DA-B0BF-6041D45BF6B0".ToLower())
            //{
            //    var res = _requestRepository.Any(i => i.UserId.ToLower() == createdUserDetails.MailNickname.ToLower() &&
            //    i.ServiceId.ToString().ToLower() == "E472F2E6-2B99-44DA-B0BF-6041D45BF6B0".ToLower()&&
            //    !(i.StatusId ==5  || i.StatusId == 7 || i.StatusId == 10 || i.StatusId == 12)
            //  ).Result;
            //    if (res)
            //        return false;
            //}
            // check if there is white list...
            string whiteListValue = visibilityKeys.Where(x => x.VisibilityCode == "WhiteList").Select(x => x.VisibilityValue).FirstOrDefault();
            if (whiteListValue != null)
            {
                if (ValidateWhiteListEmployee(whiteListValue))
                    return true;
                else
                    return validateServiceConditions();
            }

            return validateServiceConditions();

            bool ValidateErp(string value)
            {
                if (value == VisibilityStaticValues.VisibilityDefaultValue) return true;
                var isErp = value == "yes";
                return createdUserDetails?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.userId != null &&
                       isErp;
            }

            bool ValidateDomain(string value)
            {
                if (value == VisibilityStaticValues.VisibilityDefaultValue) return true;
                // if domain is null return user as gazt domain
                if (string.IsNullOrEmpty(createdUserDetails?.Domain) && value.ToLower() != "ga") return true;
                var userDomain = createdUserDetails?.Domain?.ToLower();
                var domains = value.Split(',').Select(t => t.ToLower()).ToList();
                return userDomain != null && domains.Any(t => t == userDomain.ToLower());

            }

            bool ValidateGender(string value)
            {
                if (value == VisibilityStaticValues.VisibilityDefaultValue) return true;
                return createdUserDetails?.UserProfileInfoAd?.UserType?.ToLower() == value.ToLower();
            }

            bool ValidateGrade(string value)
            {
                if (value == VisibilityStaticValues.VisibilityDefaultValue) return true;

                var userNLevelResponse = _userRepository.GetNLevelsDetails(createdUserDetails.Mail).Result;

                return (userNLevelResponse?.userLevel != null && value.Split(',').Contains(userNLevelResponse.userLevel));

            }

            bool ValidateNationality(string value)
            {
                if (value == VisibilityStaticValues.VisibilityDefaultValue) return true;
                else if (value == "saudi")
                {
                    return createdUserDetails?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nationality?.code?.ToLower() == "sau";
                }
                else
                {
                    return createdUserDetails?.UserProfileInfoErp?.data?.genericProfile?.personalInfo?.nationality?.code?.ToLower() != "sau";
                }
            }

            bool ValidateEmployee(string value)
            {
                if (value == VisibilityStaticValues.VisibilityDefaultValue) return true;
                var users = value.Split(',').Select(t => t.ToLower()).ToList();
                return users.Any(t => t.ToLower() == createdUserDetails?.MailNickname.ToLower());
            }

            bool ValidateBlackListEmployee(string value)
            {
                if (value == VisibilityStaticValues.VisibilityBlackListDefaultValue) return true;
                var users = value.Split(',').Select(t => t.ToLower()).ToList();
                return !users.Any(t => t.ToLower() == createdUserDetails?.MailNickname.ToLower());
            }

            bool ValidateWhiteListEmployee(string value)
            {
                if (value == VisibilityStaticValues.VisibilityWhiteListDefaultValue) return true;
                var users = value.Split(',').Select(t => t.ToLower()).ToList();
                return users.Any(t => t.ToLower() == createdUserDetails?.MailNickname.ToLower());
            }

            bool validateServiceConditions()
            {
                foreach (var visibility in visibilityKeys)
                {
                    var isVisibilityCode = Enum.TryParse(visibility.VisibilityCode, out VisibilityManagementEnum visibilityCode);
                    if (!isVisibilityCode)
                        //todo:add exception
                        throw new YouxelException();
                    switch (visibilityCode)
                    {
                        case VisibilityManagementEnum.ErpSystem:
                            if (ValidateErp(visibility.VisibilityValue)) continue;
                            return false;
                        case VisibilityManagementEnum.Domain:
                            if (ValidateDomain(visibility.VisibilityValue)) continue;
                            return false;
                        case VisibilityManagementEnum.Gender:
                            if (ValidateGender(visibility.VisibilityValue)) continue;
                            return false;
                        case VisibilityManagementEnum.Grade:
                            if (ValidateGrade(visibility.VisibilityValue)) continue;
                            return false;
                        case VisibilityManagementEnum.Nationality:
                            if (ValidateNationality(visibility.VisibilityValue)) continue;
                            return false;
                        case VisibilityManagementEnum.Employee:
                            if (ValidateEmployee(visibility.VisibilityValue)) continue;
                            return false;
                        case VisibilityManagementEnum.API:
                            if (ValidateAPIAsync(createdUserDetails?.UserProfileInfoAd.Mail, visibility.VisibilityValue).Result) continue;
                            return false;
                        case VisibilityManagementEnum.BlackList:
                            if (ValidateBlackListEmployee(visibility.VisibilityValue)) continue;
                            return false;

                    }

                }
                return true;
            }

            async Task<bool> ValidateAPIAsync(string email, string visibilityValue)
            {
                return await _userRepository.VisibilityValid(visibilityValue, email);
            }
        }



        public async Task<bool> SurveyValidation(Guid surveyId, Guid requestId)
        {
            try
            {
                var surveyForUser = await _surveysRepository.GetAsync(c => c.Id == surveyId);
                if (surveyForUser.RequestId == requestId)
                {
                    return true;
                }

                return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        #endregion

        #region Private Methods

        private void AddDefaultValues(List<ServiceVisibilityManagement> visibilityGroupedByService, List<string> dropdown)
        {
            var existDropdown = visibilityGroupedByService.Select(a => a.VisibilityCode).Distinct().ToList();

            var missingDropdown = dropdown.Where(a => !existDropdown.Contains(a)).ToList();

            foreach (var missedDropdown in missingDropdown)
            {
                visibilityGroupedByService.Add(new ServiceVisibilityManagement()
                {
                    VisibilityCode = missedDropdown,
                    VisibilityValue = VisibilityStaticValues.VisibilityDefaultValue,
                    ServiceId = visibilityGroupedByService.FirstOrDefault().ServiceId
                });
            }

        }

        #endregion





    }
}
