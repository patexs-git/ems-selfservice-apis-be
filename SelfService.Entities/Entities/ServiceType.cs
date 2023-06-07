using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ServiceType : Entity
    {
        public string Name { get; set; }
        public virtual ICollection<Service> Services { get; set; } = new Collection<Service>();
    }
}
