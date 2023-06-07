using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using Youxel.Dtos;

namespace SelfService.Services.Validation.SelfService
{
    public interface ISelfServiceValidation
    {
        Task<List<Service>> ValidateServicesVisibility(string email , Language language, Service[] services);
        Task<List<Service>> ValidateServicesVisibility(EmployeeInfoDto user, IEnumerable<Service> services);
        Task<bool> SurveyValidation(Guid surveyId, Guid requestId);
        bool ValidateService(Service service, EmployeeInfoDto createdUserDetails, List<ServiceVisibilityManagement> visibilityKeys);
    }
}
