using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
  public  class RequestPendingOn : Entity
    {

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string PendingOnCode { get; set; }

        public virtual ICollection<Request> Request { get; set; } = new Collection<Request>();
        public virtual ICollection<AdminDashboardRequestList> AdminDashboardRequestList { get; set; } = new Collection<AdminDashboardRequestList>();
        public virtual ICollection<Task> Task { get; set; } = new Collection<Task>();
    }
}
