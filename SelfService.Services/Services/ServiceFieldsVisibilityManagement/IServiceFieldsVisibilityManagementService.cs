using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.Dtos;

namespace SelfService.Services.Services.ServiceFieldsVisibilityManagement
{
    public interface IServiceFieldsVisibilityManagementService
    {
        Task<bool> GetServiceFieldValidation(string email,Guid serviceId,string fieldId);
        Task<bool> AddServiceFieldValidation(ServiceFieldVisibilityManagementDto DTO);
    }
}
