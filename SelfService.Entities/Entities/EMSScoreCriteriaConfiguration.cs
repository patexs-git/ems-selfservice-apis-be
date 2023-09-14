using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSScoreCriteriaConfiguration : BaseEntity<Guid>, IAudited
    {
        public string Name { get; set; }
        public decimal Score { get; set; }
        public string EMSScoreCriteriaConfigDetail { get; set; }
        public Guid? SheetId { get; set; }
        public string SheetUrl { get; set; }
        public string SheetName { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
