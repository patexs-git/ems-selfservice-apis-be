using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EntrancePermissionService
{
   public interface IEntrancePermissionService:ICrudService<EntrancePermissionRequests, AddPermissionRequestDto, PermissionRequestDto>
    {
        Task<ServiceOutput> GetAllPagedAsync(BaseParam<PermissionRequestFilter> filter);
        Task<ServiceOutput> ExportToExcelAsync(PermissionRequestFilter filter);
    }
}
