using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.PrintServicesService.ServiceFactory
{
    public interface IServiceFactory
    {
        Task<ServiceOutput> ExportServiceRequestDetailsAsPdf(string serviceName, object serviceDto);
        //Task<ServiceOutput> ExportjobinterviewServiceRequestDetailsAsPdf(string serviceName, object serviceDto);
    }
}
