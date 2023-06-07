using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Category : Entity, IAudited
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string ImageUrl { get; set; }
        public Guid? ParentId { get; set; }
        public virtual Category Parent { get; set; }
        public virtual ICollection<Category> SubCategories { get; set; } = new Collection<Category>();
        public virtual ICollection<Service> Services { get; set; } = new Collection<Service>();
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public int? Order { get; set; }
        public bool IsDeleted { get; set; }
        public ServiceCategory ServiceCategory { get; set; }
    }
}
