using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class RequestStatus : BaseEntity<int>
    {
        public int? ParentId { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string StatusCode { get; set; }
        public string StatusColor { get; set; }
        public virtual RequestStatus Parent { get; set; }
        public virtual ICollection<RequestStatus> ChildStatuses { get; set; } = new Collection<RequestStatus>();
        public virtual ICollection<AdminDashboardRequestList> AdminDashboardRequestList { get; set; } = new Collection<AdminDashboardRequestList>();
    }
}
