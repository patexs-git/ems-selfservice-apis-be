using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.BitrixIntegrationService
{
    public interface IBitrixIntegrationService
    {
        Task<ServiceOutput> GetTasksList(string userEmail, string Language, string start, string limit, string keyword);
        Task<ServiceOutput> GetTaskDetails(string taskId, string Language);
    }
}