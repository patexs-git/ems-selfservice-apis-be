using System;
using System.ComponentModel.DataAnnotations.Schema;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public  class ServiceVisibilityManagement : BaseEntity<long>
    {
        public Guid ServiceId { get; set; }
        public string VisibilityCode { get; set; }
        [Column(TypeName = "nvarchar(MAX)")]
        public string VisibilityValue { get; set; }
        public virtual Service Service { get; set; }
        public virtual VisibilityManagement VisibilityManagement { get; set; }
    }
}
