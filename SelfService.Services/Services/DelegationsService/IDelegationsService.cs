using System.Collections.Generic;
using System.Threading.Tasks;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks;
using SelfService.Services.Services.DelegationsService.Dto;
using SelfService.Services.Services.TasksService.Dto;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.DelegationsService
{
   public interface IDelegationsService : ICrudService<Delegations, AddDelegationDto, DelegationDto>
   {
       Task<ServiceOutput> GetAllAsync(string userName , string domain);
        //Task<ServiceOutput> AddAsync(AddDelegationDto delegationDto);
        //Task<ServiceOutput> UpdateAsync(AddDelegationDto delegationDto);
        Task<ServiceOutput> AddDelegatePortalAsync(AddDelegationDto delegationDto,string userName);
        Task<ServiceOutput> AddDelegateAdminAsync(AddDelegationDto delegationDto);
        Task<ServiceOutput> UpdateDelegatePortalAsync(AddDelegationDto delegationDto, string userName);
        Task<ServiceOutput> UpdateDelegateAdminAsync(AddDelegationDto delegationDto);
       Task<DelegationDto> GetByCodeAsync(string leaveId);
       Task<List<GetDelegatedTasksBody>> GetUsersDelegateUSerAsync(string userMail);
       Task<ServiceOutput> DelegateTask(DelegateTaskDto dto, string domain, string assignFromUsername,string userEmail);
       Task<ServiceOutput> DelegateTasks(DelegateEmployeeTasksDto dto, string domain, string assignFromUsername);
       Task<ServiceOutput> CheckIfUserAssignBefore(DelegateTaskDto dto, string domain, string assignFromUsername,string userEmail);
       Task<ServiceOutput> DelegateEMSTasks(DelegateEMSTasksDto dto, string domain, string assignFromUsername, string userEmail);
   }
}
