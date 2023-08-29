using Microsoft.AspNetCore.Http;
using SelfService.Domain.DTO.EmployeeExemption;
using System;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeExemptionService
{
    public interface IEmployeeExemptionService
    {
        ServiceOutput UploadFile(IFormFile file);
        Task<ServiceOutput> GetAllAsync(BaseParam<EmployeeExemptionFilter> filter);
        Task<ServiceOutput> GetByIdAsync(Guid id);
        Task<ServiceOutput> DeleteByIdAsync(Guid id);
    }
}
