using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
   public class RequestActivityType : Entity
    {

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public virtual ICollection<RequestActivity> RequestActivity { get; set; } = new Collection<RequestActivity>();
    }
}
