using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.LookupService
{
    public interface ILookupService
    {
        Task<ServiceOutput> GetAllStatusesAsync();
        Task<ServiceOutput> GetAllPendingOnsAsync();
        Task<ServiceOutput> GetAllServicesAsync();
        Task<ServiceOutput> GetAllActionsAsync();
        Task<ServiceOutput> GetConsoleServices(string userId);
        ServiceOutput GetRelativeRelationship();
        Task<ServiceOutput> GetEMSServices();
    }
}
