using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSScoreCriteriaEmployeeConfiguration : BaseEntity<Guid>
    {
        public string EmployeeCode { get; set; }
        public DateTime ValidDate { get; set; }
        public Guid? EMSScoreCriteriaConfigurationId { get; set; }
        public virtual EMSScoreCriteriaConfiguration EMSScoreCriteriaConfiguration { get; set; }
    }
}
