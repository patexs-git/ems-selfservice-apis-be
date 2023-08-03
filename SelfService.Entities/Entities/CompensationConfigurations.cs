using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class CompensationConfigurations : Entity, IAudited
    {
        public Guid AttatchId { get; set; }
        public string Url { get; set; }
        public string FileName { get; set; }
        public string Detials { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
