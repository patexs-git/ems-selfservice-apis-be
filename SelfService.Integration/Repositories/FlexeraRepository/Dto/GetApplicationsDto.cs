using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.FlexeraRepository.Dto
{
    public class Datum
    {
        public string applicationType { get; set; }
        public string applicationIntegrated { get; set; }
        public string applicationName { get; set; }
    }

    public class GetApplicationsDto
    {
        public List<Datum> data { get; set; }
        public dynamic additionalInfo { get; set; }
        public string result { get; set; }
        public string message { get; set; }
    }
}
