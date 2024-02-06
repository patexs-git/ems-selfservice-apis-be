using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto;
using SelfService.Services.Services.UserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.ServiceFieldsVisibilityManagement
{
    public class ServiceFieldsVisibilityManagementService : IServiceFieldsVisibilityManagementService
    {
        private readonly IServiceFieldsVisibilityManagementRepo _serviceFieldsVisibilityManagementRepo;
        private readonly IUnitOfWork _uow;
        private readonly IUserCacheService _userCacheService;
        public ServiceFieldsVisibilityManagementService(IUnitOfWork uow,
            IUserCacheService userCacheService)
        {
            _uow = uow;
            _userCacheService = userCacheService;
                _serviceFieldsVisibilityManagementRepo = _uow.GetRepository<IServiceFieldsVisibilityManagementRepo>(); 
        }

        public async Task<bool> AddServiceFieldValidation(ServiceFieldVisibilityManagementDto DTO)
        {
            var old = await _serviceFieldsVisibilityManagementRepo.FirstOrDefaultAsync(x => x.FieldId == DTO.FieldId);
            if (old != null)
            {
                old.VisibilityValue = DTO.Value;
                old.VisibilityCode=DTO.VisibilityCode;
                await _serviceFieldsVisibilityManagementRepo.UpdateAsync(old);
                return true;
            }
            var entity = new Entities.Entities.ServiceFieldsVisibilityManagement
            {
                FieldId = DTO.FieldId,
                ServiceId = DTO.ServiceId,
                VisibilityCode = DTO.VisibilityCode,
                VisibilityValue = DTO.Value
            };
            var row=await _serviceFieldsVisibilityManagementRepo.AddAsync(entity);
            if(row != null) return true;
            return false;

        }

        public async Task<bool> GetServiceFieldValidation(string email, Guid serviceId, string fieldId)
        {
            var userData = await _userCacheService.RestoreUserFromCache(email, Language.En);
            if (userData == null)
            {
                return false;
            }
            var visibility = await _serviceFieldsVisibilityManagementRepo.GetAsync(x => x.ServiceId == serviceId);
            if (visibility == null)
            {
                return true;
            }
            if(visibility.VisibilityCode=="Employee"&&visibility.VisibilityValue== "all") return true;
            string[] value=visibility.VisibilityValue.Split(',');
            if(value.Contains(userData.MailNickname) && visibility.VisibilityCode=="Employee")return true;
            return false;
        }
    }
}
