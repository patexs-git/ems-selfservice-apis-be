using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.BitrixIntegrationService
{
    public interface IBitrixIntegrationService
    {
        Task<ServiceOutput> GetTasksList(string userEmail, string Language);
        Task<ServiceOutput> GetTaskDetails(string taskId, string Language);
    }
}