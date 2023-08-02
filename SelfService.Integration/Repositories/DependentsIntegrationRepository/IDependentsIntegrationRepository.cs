using SelfService.Integration.Repositories.DependentsIntegrationRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.DependentsIntegrationRepository
{
    public interface IDependentsIntegrationRepository
    {
        Task<GetDependentResponse> GetDependants(string employeeId);
    }
}
