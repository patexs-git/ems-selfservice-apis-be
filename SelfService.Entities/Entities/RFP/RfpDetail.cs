using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{   
    public class RfpDetail : Entity
    { 
        public string RfpNumber { get; set; }
        public string PrNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreationDate { get; set; }
        public virtual ICollection<PrDetail> PrList { get; set; } = new Collection<PrDetail>();
        public virtual ICollection<PoDetail> PoList { get; set; } = new Collection<PoDetail>();
    }

    public class PrDetail : Entity
    {
        public Guid RfpId { get; set; }
        public string RfpNumber { get; set; }
        public string PrNumber { get; set; }
        public string PrRequestNumber { get; set; }
        public string Details { get; set; }
        //public string ProjectCode { get; set; }
        public virtual RfpDetail Rfp { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }

    public class PoDetail : Entity 
    {
        public Guid RfpId { get; set; }
        public string RfpNumber { get; set; }
        public string PoRequestNumber { get; set; }
        public string PoNumber { get; set; }  
        public string Details { get; set; }
        //public string ProjectCode { get; set; }
        public virtual RfpDetail Rfp { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }
}
