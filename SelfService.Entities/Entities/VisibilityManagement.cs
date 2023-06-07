using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public partial class VisibilityManagement : BaseEntity<string>
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public virtual ICollection<ServiceVisibilityManagement> ServiceVisibilityManagements { get; set; } = new Collection<ServiceVisibilityManagement>();
    }
}
