using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSRotationPlanPreparation
{
    public interface IEMSRotationPlanPreparationService
    {
        Task<ServiceOutput> AddAsync(string rotationPlanPreparation, string userName);
        Task<ServiceOutput> GetAsync();
    }
}
