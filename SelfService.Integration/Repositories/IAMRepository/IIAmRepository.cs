using SelfService.Integration.Repositories.IAMRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.IAMRepository
{
    public interface IIAmRepository
    {
        Task<ServiceOutput> GetApplications();
        Task<ServiceOutput> GetApplicationsFilter(string applicationType);
        Task<ServiceOutput> GetAttributes(string appName, string requestType, string userName);
        Task<ServiceOutput> GetNotIntgeratedAttributes(string appName);
        Task<ServiceOutput> GetEntitlements(string appName, string UserType);
        Task<ServiceOutput> GetEntitlementsWithParent(string appName, string type, string parentId);
        Task<ServiceOutput> GetRequestTypes(string appName, string? userName);
    }
}
