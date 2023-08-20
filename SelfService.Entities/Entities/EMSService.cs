using System;
using System.Collections.Generic;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSService: BaseEntity<Guid>
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public virtual List<EMSServiceGroup> EMSServiceGroups { get; set; } = new List<EMSServiceGroup>();
    }
}