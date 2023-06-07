using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTOS.Common;
using SelfService.Domain.DTOS.VisibilityManagement;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Services.Helpers;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using IUserRepository = SelfService.Integration.Repositories.UserRepository.IUserRepository;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Services.Services.VisibilityManagement
{
    public class VisibilityManagementService : ServiceResponse, IVisibilityManagementService
    {
        #region Fields

        private readonly IServiceVisibilityManagementRepository _serviceVisibilityManagementRepository;
        private readonly IVisibilityManagementRepository _visibilityManagementRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _uow;
        private readonly IUserRepository _userRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly VisibilityStaticValues _visibilityStaticValues;

        #endregion Fields
        #region Constructors

        public VisibilityManagementService(IMapper mapper, IUnitOfWork uow, IConfiguration configuration,
            IUserRepository userRepository, VisibilityStaticValues visibilityStaticValues)
        {
            _mapper = mapper;
            _uow = uow;
            _configuration = configuration;
            _userRepository = userRepository;
            _visibilityStaticValues = visibilityStaticValues;
            _serviceVisibilityManagementRepository = _uow.GetRepository<IServiceVisibilityManagementRepository>();
            _serviceRepository = _uow.GetRepository<IServiceRepository>();
            _visibilityManagementRepository = _uow.GetRepository<IVisibilityManagementRepository>();
        }

        #endregion Constructors

       

        #region Public Methods

        public async Task<ServiceOutput> GetByServiceId(Guid serviceId, Language language)
        {
           var checkServiceResult=await CheckServiceFound(serviceId);
            var entities = (await _serviceVisibilityManagementRepository.FindAllAsync(x => x.ServiceId == serviceId,
                include: a => a.Include(x => x.VisibilityManagement))).ToArray();
            var employeeVisibility = entities.FirstOrDefault(t =>
                t.VisibilityCode.ToLower() == VisibilityManagementEnum.Employee.ToString().ToLower());
            var blacListVisibility = entities.FirstOrDefault(t =>
                t.VisibilityCode.ToLower() == VisibilityManagementEnum.BlackList.ToString().ToLower());
            var whiteListVisibility = entities.FirstOrDefault(t =>
                t.VisibilityCode.ToLower() == VisibilityManagementEnum.WhiteList.ToString().ToLower());
            var categoryVisibilities = entities.Where(t =>
                t.VisibilityCode.ToLower() != VisibilityManagementEnum.Employee.ToString().ToLower()).ToArray();

            var visibilityCategories = GetCategories(categoryVisibilities);
            var visibilityEmployees = await GetEmployees(employeeVisibility);
            var visibilityBlackListEmployees = await GetBlackListEmployees(blacListVisibility);
            var visibilityWhiteListEmployees = await GetWhiteListEmployees(whiteListVisibility);
            var result = new VisibilityDetailDto
            {
                Categories = visibilityCategories == null && visibilityEmployees == null
                    ? await GetDefaultCategories()
                    : visibilityEmployees == null? await GetFullCategories(visibilityCategories):null,
                Employees = visibilityEmployees,
                BlackListEmployees = visibilityBlackListEmployees,
                WhiteListEmployees = visibilityWhiteListEmployees
            };
            return GetResponse(result);
        }


        public async Task<ServiceOutput> AddRange(Guid serviceId, params VisibilityValueDto[] visibilities)
        {
            var checkServiceResult = await CheckServiceFound(serviceId);
           var checkValuesResult= await CheckValues(visibilities);
           if (checkValuesResult != null) return checkValuesResult;
            //Delete Old Values
            await DeleteOldValues(serviceId);
            //Set Service Id in Visibility Value Dto
            SetServiceId(serviceId, visibilities);

            //Mapping and save
            var entities = _mapper.Map<List<ServiceVisibilityManagement>>(visibilities);
            await _serviceVisibilityManagementRepository.AddRangeAsync(entities);
            await _uow.CommitAsync();
            return GetResponse(true);
        }


        public async Task<ServiceOutput> AddEmployeesWithVisibilityCode(string visibilityCode, List<string> userIds)
        {
            var services = (await _serviceRepository.GetAllAsync(s => s.VisibilityCode == visibilityCode)).Select(s=>s.Id);
            foreach (var serviceId in services)
            {
                var x = await AddEmployeesById(serviceId, userIds);
            }    
            return GetResponse(true);
        }


        public async Task<ServiceOutput> AddEmployeesById(Guid serviceId, List<string> userIds)
        {
            var values = "";
            var users = await _userRepository.GetUsersByIds(userIds);
            foreach (var item in users)
            {

                values += item.MailNickname + ",";
            }
            values = values.Remove(values.Count() - 1);
            VisibilityValueDto[] visibilities = new VisibilityValueDto[]
            {
                new VisibilityValueDto(){
                VisibilityCode = VisibilityManagementEnum.Employee,
                VisibilityValue = !(string.IsNullOrEmpty(values) || string.IsNullOrWhiteSpace(values))
                    ? values
                    : VisibilityStaticValues.VisibilityDefaultValue }
            };
            var checkServiceResult = await CheckServiceFound(serviceId);
            var checkValuesResult= await CheckValues(visibilities);
            if (checkValuesResult != null) return checkValuesResult;
            //Delete Old Values
            await DeleteOldValues(serviceId);
            //Set Service Id in Visibility Value Dto
            SetServiceId(serviceId, visibilities);

            //Mapping and save
            var entities = _mapper.Map<List<ServiceVisibilityManagement>>(visibilities);
            await _serviceVisibilityManagementRepository.AddRangeAsync(entities);
            await _uow.CommitAsync();
            return GetResponse(true);
        }

        #endregion Public Methods

        #region Private Methods

        private async Task<bool> CheckServiceFound(Guid serviceId)
        {
            var isFoundService = await _serviceRepository.Any(t => t.Id == serviceId && t.IsDeleted != true);
            if (!isFoundService) throw new EntityNotFoundException(serviceId.ToString());

            return true;
        }
        private async Task DeleteOldValues(Guid serviceId)
        {
            var visibilitiesEntities =
                (await _serviceVisibilityManagementRepository.GetAllAsync(a => a.ServiceId == serviceId)).ToArray();

            if (visibilitiesEntities.Length != 0)
                _serviceVisibilityManagementRepository.DeleteRange(visibilitiesEntities.ToList());
        }

        private void SetServiceId(Guid serviceId, VisibilityValueDto[] visibilities)
        {
            foreach (var visibility in visibilities)
                visibility.ServiceId = serviceId;
        }

        private IEnumerable<VisibilityCategoryDto> GetCategories(ServiceVisibilityManagement[] categoryVisibilities)
        {
            if (!categoryVisibilities.Any()) return null;
            return _mapper.Map<IEnumerable<VisibilityCategoryDto>>(categoryVisibilities);
        }

        private async Task<IEnumerable<VisibilityCategoryDto>> GetDefaultCategories()
        {
            var categoryVisibilities = await _visibilityManagementRepository.GetAllAsync(t =>
                t.Id.ToLower() != VisibilityManagementEnum.Employee.ToString().ToLower());
            return _mapper.Map<IEnumerable<VisibilityCategoryDto>>(categoryVisibilities);
        }

        private async Task<IEnumerable<VisibilityCategoryDto>> GetFullCategories(
            IEnumerable<VisibilityCategoryDto> categories)
        {
            var categoryList =
                categories != null ? categories.ToList() : new List<VisibilityCategoryDto>();

            var availableCodes = categoryList.Select(t => t.VisibilityCode.ToString().ToLower());
            var missingVisibilities =
                await _visibilityManagementRepository.GetAllAsync(t => !availableCodes.Contains(t.Id.ToLower()) && t.Id.ToLower() != VisibilityManagementEnum.Employee.ToString().ToLower());
            var missingDtoList = _mapper.Map<IEnumerable<VisibilityCategoryDto>>(missingVisibilities);
            categoryList.AddRange(missingDtoList);
            return categoryList;
        }

        private async Task<VisibilityEmployeeDto> GetEmployees(ServiceVisibilityManagement employeeVisibility)
        {
            if (employeeVisibility == null) return null;
            var isAny = employeeVisibility.VisibilityValue.ToLower() == VisibilityStaticValues.VisibilityDefaultValue;
            if (isAny) return new VisibilityEmployeeDto { IsAll = true };
            var userIds = employeeVisibility.VisibilityValue.Split(',');
            var users = await _userRepository.GetUsersByIds(userIds);

            return new VisibilityEmployeeDto
            {
                IsAll = false,
                Employees = users.Select(a => new EmployeeOutputDto
                {
                    Id = Guid.Parse(a.Id),
                    Name = a.Name,
                    Title = a.JobTitle,
                    Photo = _configuration["MicroServicesBaseUrls:FileManagerService"] + _configuration["MicroServicesEndPoints:FileManager:GetUserImageByMail"] + "?userMail=" + a.Mail,
                    MailNickname = a.MailNickname
                })
            };
        }
         private async Task<VisibilityBlackListDto> GetBlackListEmployees(ServiceVisibilityManagement employeeVisibility)
        {
            if (employeeVisibility == null) return null;
            var isAny = employeeVisibility.VisibilityValue.ToLower() == VisibilityStaticValues.VisibilityDefaultValue;
            if (isAny) return new VisibilityBlackListDto { None = true };
            var userIds = employeeVisibility.VisibilityValue.Split(',');
            var users = await _userRepository.GetUsersByIds(userIds);

            return new VisibilityBlackListDto
            {
                None = false,
                Employees = users.Select(a => new EmployeeOutputDto
                {
                    Id = Guid.Parse(a.Id),
                    Name = a.Name,
                    Title = a.JobTitle,
                    Photo = _configuration["MicroServicesBaseUrls:FileManagerService"] + _configuration["MicroServicesEndPoints:FileManager:GetUserImageByMail"] + "?userMail=" + a.Mail,
                    MailNickname = a.MailNickname
                })
            };
        } 
        private async Task<VisibilityWhiteListDto> GetWhiteListEmployees(ServiceVisibilityManagement employeeVisibility)
        {
            if (employeeVisibility == null) return null;
            var isAny = employeeVisibility.VisibilityValue.ToLower() == VisibilityStaticValues.VisibilityDefaultValue;
            if (isAny) return new VisibilityWhiteListDto { Non = true };
            var userIds = employeeVisibility.VisibilityValue.Split(',');
            var users = await _userRepository.GetUsersByIds(userIds);

            return new VisibilityWhiteListDto
            {
                Non = false,
                Employees = users.Select(a => new EmployeeOutputDto
                {
                    Id = Guid.Parse(a.Id),
                    Name = a.Name,
                    Title = a.JobTitle,
                    Photo = _configuration["MicroServicesBaseUrls:FileManagerService"] + _configuration["MicroServicesEndPoints:FileManager:GetUserImageByMail"] + "?userMail=" + a.Mail,
                    MailNickname = a.MailNickname
                })
            };
        }

        private async Task<ServiceOutput> CheckValues(params VisibilityValueDto[] visibilities)
        {
            foreach (var visibility in visibilities)
            {
                var value=  await CheckValue(visibility);
                if (value != null)
                    return value;
            }

            return null;
        }

        private async Task<ServiceOutput> CheckValue(VisibilityValueDto visibility)
        {
            switch (visibility.VisibilityCode)
            {
                case VisibilityManagementEnum.ErpSystem:
                   return CheckValue(visibility.VisibilityValue,_visibilityStaticValues.VisibilityErpValues);
                case VisibilityManagementEnum.Gender:
                    return CheckValue(visibility.VisibilityValue,_visibilityStaticValues.VisibilityGenderValues);
                case VisibilityManagementEnum.Grade:
                    return CheckValue(visibility.VisibilityValue,_visibilityStaticValues.VisibilityGradeValues);
                case VisibilityManagementEnum.Nationality:
                    return CheckValue(visibility.VisibilityValue,_visibilityStaticValues.VisibilityNationalityValues);
                case VisibilityManagementEnum.Employee:
                    return await CheckValueEmployee(visibility.VisibilityValue);
                case VisibilityManagementEnum.BlackList:
                    return await CheckValueEmployee(visibility.VisibilityValue);
                case VisibilityManagementEnum.WhiteList:
                    return await CheckValueEmployee(visibility.VisibilityValue);
                case VisibilityManagementEnum.Domain:
                    return CheckValue(visibility.VisibilityValue, _visibilityStaticValues.VisibilityDomainValues); 
  
            }

            return null;
        }

        private ServiceOutput CheckValue(string value, IEnumerable<string> defaultValue)
        {
            var ids = value.Split(',').Select(t => t.ToLower().Trim());
            if (!defaultValue.Intersect(ids).Any())
                return GetResponse(null, "ERR_Internal_27", false);
            return null;
        }

        private async Task<ServiceOutput> CheckValueEmployee(string value)
        {
            if (value.ToLower()==VisibilityStaticValues.VisibilityDefaultValue) return null;
            if (value.ToLower()==VisibilityStaticValues.VisibilityBlackListDefaultValue) return null;
            if (value.ToLower()==VisibilityStaticValues.VisibilityWhiteListDefaultValue) return null;
            var ids = value.Split(',').Select(t => t.Trim()).Distinct().ToList();
            var users =( await _userRepository.GetUsersByIds(ids)).ToList();
            if (users.Count < ids.Count)
            {
                var notFoundUser = ids.Where(t => users.All(x => x.MailNickname.ToLower() != t.ToLower()));
                return GetResponse(string.Join(',', notFoundUser), "ERR_Internal_20", false);
            }

            return null;
            //foreach (var id in ids)
            //{
            //    if (!Guid.TryParse(id, out _)) throw new YouxelException($"invalid id : {id}");
            //}
        }


        #endregion Private Methods
    }
}