using SelfService.Services.Services.InternalJobOverviewDashboardService.InternalJobOverviewDashboardDto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService
{
    public interface IInternalJobOverviewDashboardService
    {
        Task<ServiceOutput> GetOverviewDashboardCardsCounts(InternalJobOverviewDashboardRequest filter);
    }
}
