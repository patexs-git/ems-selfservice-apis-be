using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSMobilityEngineViolations : BaseEntity<Guid>
    {
        public string EmployeeCode { get; set; }
        public string Port { get; set; }
        public DateTime? ViolationDate { get; set; }
        public string ViolationType { get; set; }
        //public Guid MobilityEngineConfigurationId { get; set; }
        //public virtual EMSMobilityEngineConfiguration MobilityEngineConfiguration { get; set; }
    }
}
