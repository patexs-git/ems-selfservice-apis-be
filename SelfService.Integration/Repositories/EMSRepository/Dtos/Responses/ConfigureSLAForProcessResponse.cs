using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class ConfigureSLAForProcessResponse
    {
        public Status_ Status { get; set; }
    }
    public class Status_
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }
}
