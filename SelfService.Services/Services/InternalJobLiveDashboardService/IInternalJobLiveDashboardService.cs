using SelfService.Services.Services.InternalJobLiveDashboardService.Dto;
//using SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobLiveDashboardService
{
    public interface IInternalJobLiveDashboardService
    {
        Task<ServiceOutput> GetAllCardsLiveDashboardCounts(string role, string userEmail);
        Task<ServiceOutput> GetAllPositions();

    }
}
