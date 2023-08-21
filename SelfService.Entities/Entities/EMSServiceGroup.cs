using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSServiceGroup : BaseEntity<Guid>
    {
        public Guid EMSServiceId { get; set; }
        public virtual EMSService EMSService { get; set; } = null!;

        public Guid EMSGroupId { get; set; }
        public virtual EMSGroup EMSGroup { get; set; } = null!;
    }
}