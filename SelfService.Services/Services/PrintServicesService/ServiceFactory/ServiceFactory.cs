using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.PrintServicesService.ServiceFactory
{
    public class ServiceFactory : ServiceResponse, IServiceFactory
    {
        private readonly Func<string, IService> _service;
        public ServiceFactory(Func<string, IService> service)
        {
            _service = service;
        }

        //public async Task<ServiceOutput> ExportjobinterviewServiceRequestDetailsAsPdf(string serviceName, object serviceDto)
        //{
        //    return serviceName switch
        //    {
        //        //"NewEmployeeDirect" => GetResponse(await _service("NewEmployeeDirect").ExportServiceRequestDetailsAsPdf(serviceDto)),
        //        "NewAutomatingJobInterviewsForm" => GetResponse(await _service("NewAutomatingJobInterviewsForm").ExportjobinterviewServiceRequestDetailsAsPdf(serviceDto)),
        //        _ => GetResponse(false)


               


        //    };
        //}

        public async Task<ServiceOutput> ExportServiceRequestDetailsAsPdf(string serviceName, object serviceDto) 
        { 

           
            
            return serviceName switch
            {
                "NewEmployeeDirect" => GetResponse(await _service("NewEmployeeDirect").ExportServiceRequestDetailsAsPdf(serviceDto)),
               "NewAutomatingJobInterviewsForm" => GetResponse(await _service("NewAutomatingJobInterviewsForm").ExportjobinterviewServiceRequestDetailsAsPdf(serviceDto)),
                "CertificateOfEmployeeAsPdf" => GetResponse(await _service("CertificateOfEmployeeAsPdf").ExportCertificateOfEmployeeAsPdf(serviceDto)),
                "CertificateOfKafaatTrianeeAsPdf" => GetResponse(await _service("CertificateOfKafaatTrianeeAsPdf").ExportCertificateOfKafaatTrianeeAsPdf(serviceDto)),
                    _ => GetResponse(false)


                //"NewAutomatingJobInterviewsForm" => GetResponse(await _service("NewAutomatingJobInterviewsForm").ExportjobinterviewServiceRequestDetailsAsPdf(serviceDto)),
                //_ => GetResponse(false)


            };
        }
    }
}
