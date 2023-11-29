using Microsoft.AspNetCore.Http;
using SelfService.Domain.DTO.EmployeeExemption;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeExemptionService
{
    public interface IEmployeeExemptionService
    {
        ServiceOutput UploadFile(IFormFile file);
        Task<ServiceOutput> GetAllAsync(EmployeeExemptionFilter filter);
        Task<ServiceOutput> GetByIdAsync(Guid id);
        Task<ServiceOutput> DeleteByIdAsync(Guid id);
        Task<ServiceOutput> AddEmployeeExemptions(List<string> employeeIds, string requestOrder);
        Task<ServiceOutput> ExportEmployeeExemptions(ExportEmployeeExemptionsFilter filter);
    }
}
