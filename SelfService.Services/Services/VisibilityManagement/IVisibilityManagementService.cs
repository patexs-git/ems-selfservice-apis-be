using System;
using System.Threading.Tasks;
using Youxel.Dtos;
using SelfService.Domain.DTOS.VisibilityManagement;
using Youxel.BaseServices.Models;
using System.Collections.Generic;

namespace SelfService.Services.Services.VisibilityManagement
{
    public interface IVisibilityManagementService
    {
        Task<ServiceOutput> AddRange(Guid serviceId, params VisibilityValueDto[] visibilities);
        Task<ServiceOutput> GetByServiceId(Guid serviceId, Language language);
        Task<ServiceOutput> AddEmployeesById(Guid serviceId, List<string> userIds);
        Task<ServiceOutput> AddEmployeesWithVisibilityCode(string visibilityCode, List<string> userIds);

    }
}
