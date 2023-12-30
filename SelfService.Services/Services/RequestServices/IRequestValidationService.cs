using SelfService.Domain.DTO;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System;
using System.Threading.Tasks;
using Youxel.Dtos;

namespace SelfService.Services.Services.RequestServices
{
    public interface IRequestValidationService
    {
        Task<FluentValidation.Results.ValidationResult> IsValid(Guid serviceId, EmployeeInfoDto userEmail, EmployeeInfoDto userForEmail, InitiateRequestDtoRoot payload, Language languageCode, string platform, string leaveRequestId = null);
    }
}
