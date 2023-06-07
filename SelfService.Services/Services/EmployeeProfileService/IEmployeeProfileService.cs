using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EmployeeProfileService
{
    public interface IEmployeeProfileService
    {
        Task<ServiceOutput> GetEmployeeProfile(string userEmail);
    }
}
