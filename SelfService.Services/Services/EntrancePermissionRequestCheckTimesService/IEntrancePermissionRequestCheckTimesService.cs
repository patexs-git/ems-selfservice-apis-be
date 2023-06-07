using System.Threading.Tasks;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;
using Youxel.BaseServices;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EntrancePermissionRequestCheckTimesService
{
   public interface IEntrancePermissionRequestCheckTimesService : ICrudService<EntrancePermissionRequestCheckTimes, AddRequestCheckTimesDto, RequestCheckTimesDto>
   {
       Task<ServiceOutput> ExportToExcelCheckInTimesAsync(PermissionRequestFilter filter);
   }
}
