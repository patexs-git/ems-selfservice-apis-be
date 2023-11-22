using SelfService.Services.Services.DependentService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.DependentService
{
    public interface IDependentService
    {
        Task<ServiceOutput> AddNewDependent(DependentDto dto);
        Task<ServiceOutput> DeleteDependent(DependentDto dto);
        Task<ServiceOutput> GetDependentList(RelatedPersonIdExternalListDto relatedPersonIdExternalList,string userEmail);
        Task<ServiceOutput> GetDependents(string userEmail);
        Task<ServiceOutput> UpdateDependent(DependentDto dto);
    }
}
