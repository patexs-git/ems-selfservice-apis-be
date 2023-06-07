using SelfService.Integration.Repositories.BitrixIntegrationRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.BitrixIntegrationRepository
{
    public interface IBitrixIntegrationRepository
    {
        Task<GetTasksListResponse> GetTasksList(string userEmail, string Language, string start, string limit, string keyword);
        Task<GetTaskDetailsResponse> GetTaskDetails(string taskId, string Language);
    }
}
