using System;
using System.Threading.Tasks;
using SelfService.Entities.Entities; 
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EducationExpectionService
{
    public interface  IEducationExpectionService 
    {
        Task<ServiceOutput> GetEducationExpectionForEmployeeId(string id);

    }
}
