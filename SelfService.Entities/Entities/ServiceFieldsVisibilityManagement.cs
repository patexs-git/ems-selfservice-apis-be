using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ServiceFieldsVisibilityManagement : BaseEntity<long>
    {
        public string FieldId { get; set; }
        public Guid ServiceId { get; set; }
        public string VisibilityCode { get; set; }
        [Column(TypeName = "nvarchar(MAX)")]
        public string VisibilityValue { get; set; }
        public virtual Service Service { get; set; }
        public virtual VisibilityManagement VisibilityManagement { get; set; }
    }
}
