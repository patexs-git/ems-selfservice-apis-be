using Microsoft.AspNetCore.Http;
using SelfService.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace SelfService.Services.Services.EmployeeExemptionService
{
    public class EmployeeExemptionService: IEmployeeExemptionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _userName;
        private readonly IEmployeeExemptionRepository _employeeExemptionRepository;

        public EmployeeExemptionService(IHttpContextAccessor httpContextAccessor,IEmployeeExemptionRepository employeeExemptionRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _userName = _httpContextAccessor.HttpContext.User.FindFirstValue("user");
            _employeeExemptionRepository = employeeExemptionRepository;
        }

        
    }
}
