using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.EmployeeProfile;
using SelfService.Services.Services.EmployeeProfileService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Microsoft.Extensions.Logging;
using SelfService.Entities.Entities;
using Youxel.EntityFramework;
using System;
using System.Collections.Generic;
using SelfService.Domain.Lookup.EMS;
using Newtonsoft.Json;
using SelfService.Integration.Repositories.UserRepository;
using Youxel.Dtos;
using Youxel.Helpers.Regex;
using SelfService.Services.Helpers.EMS.CompetencyPreaparing;
using SelfService.Services.Services.JobInternal;

namespace SelfService.Services.Services.EmployeeProfileService
{
    public class EmployeeProfileService : ServiceResponse, IEmployeeProfileService
    {
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly ILogger _logger;
        public EmployeeProfileService(IEmployeeProfileRepository employeeProfileRepository, IMapper mapper, IUnitOfWork unitOfWork, IUserRepository userRepository,
            ILogger<InternalJobService> logger)
        {
            _employeeProfileRepository = employeeProfileRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<ServiceOutput> GetEmployeeProfile(string userEmail)
        {
            if (string.IsNullOrWhiteSpace(userEmail))
                return GetResponse(null, "ERR_Internal_27", false);

            var employeeProfile = await _employeeProfileRepository.GetAsync(e => e.EmployeeEmail == userEmail);
            if (employeeProfile == null)
                return GetResponse(null, "ERR_Internal_27", false);

            var data = _mapper.Map<GetEmployeeProfileDto>(employeeProfile);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> CreatEmployeeProfile(EmployeeProfileAddOrEditDto employeeProfileAddOrEditDto)
        {
            try {
                if (employeeProfileAddOrEditDto == null)
                {
                    return GetResponse(null, "ERR_EMS_53", false);
                }

                var empData = await _employeeProfileRepository.FirstOrDefaultAsync(x => x.EmployeeCode == employeeProfileAddOrEditDto.EmployeeCode);
                PreparingDataEmpProfile(employeeProfileAddOrEditDto);
                var employeeProfileEntity = _mapper.Map<EmployeeProfile>(employeeProfileAddOrEditDto);

                if (empData == null)
                {
                    await _employeeProfileRepository.AddAsync(employeeProfileEntity);
                }
                else
                {
                    employeeProfileEntity.Id = empData.Id;
                    await _employeeProfileRepository.UpdateAsync(employeeProfileEntity);
                }

                var affectedRows = await _unitOfWork.CommitAsync();
                if (affectedRows <= 0)
                {
                    return GetResponse(null, "ERR_Internal_23", false);
                }

                return GetResponse(null, "SUCCESS_09");
            }
            catch (Exception ex)
            {
                var emsRunTimeObject = new EMSLoggerModel();
                emsRunTimeObject.Model = employeeProfileAddOrEditDto;
                emsRunTimeObject.Exception = ex;

                _logger.LogError("EMS Log Error Add Or Update Employee Profile, BPM Integration " + JsonConvert.SerializeObject(emsRunTimeObject));

                return GetResponse(null, "ERR_Internal_23", false);
            }
        }

        public async Task<ServiceOutput> DeleteEmployeeProfile(string empCode)
        {
            try {
                var empProfileEntity = await _employeeProfileRepository.GetAsync(s => s.EmployeeCode == empCode);

                if (empProfileEntity == null) return GetResponse(null, "ERR_EMS_54",false);

                _employeeProfileRepository.Delete(empProfileEntity);
                await _unitOfWork.CommitAsync();

                return GetResponse(true, "SUCCESS_11");
            }
            catch (Exception ex)
            {
                return GetResponse(null, "ERR_Internal_23", false);
            }

        }


        #region privatMetod
        private void PreparingDataEmpProfile(EmployeeProfileAddOrEditDto employeeProfileAddOrEditDto) {
            employeeProfileAddOrEditDto.Competency = CompetencyPreaparing.PreparingCompetency(employeeProfileAddOrEditDto.CompetencyReq);
            #region PreparinEmpInfoDeteals
            var empInfoDeteals = _userRepository.ProfileDetails(Regex.GetUserId(employeeProfileAddOrEditDto.EmployeeEmail), Language.En).Result;
            if (empInfoDeteals != null)
            {
                employeeProfileAddOrEditDto.Phone = empInfoDeteals.Phone;
                employeeProfileAddOrEditDto.GenderCode = empInfoDeteals.UserProfileCustomInfoERP.data.genericProfile.employeePersonalInfo.gender;
                employeeProfileAddOrEditDto.GenderEn = empInfoDeteals.UserProfileCustomInfoERP.data.genericProfile.employeePersonalInfo.genderName;
                employeeProfileAddOrEditDto.GenderAr = empInfoDeteals.UserProfileCustomInfoERP.data.genericProfile.employeePersonalInfo.genderName;
                employeeProfileAddOrEditDto.NationalityCode = empInfoDeteals.UserProfileInfoErp.data.genericProfile.personalInfo.nationality.code;
                employeeProfileAddOrEditDto.NationalityAr = empInfoDeteals.UserProfileInfoErp.data.genericProfile.personalInfo.nationality.country;
                employeeProfileAddOrEditDto.NationalityEn = empInfoDeteals.UserProfileInfoErp.data.genericProfile.personalInfo.nationality.country;
                employeeProfileAddOrEditDto.ManagerCode = empInfoDeteals.UserProfileInfoErp.data.genericProfile.managerInfo.userId;
                employeeProfileAddOrEditDto.ManagerEmail = empInfoDeteals.UserProfileInfoErp.data.genericProfile.managerInfo.email;
            }

            #endregion
        }
        
       

        #endregion

    }
}
