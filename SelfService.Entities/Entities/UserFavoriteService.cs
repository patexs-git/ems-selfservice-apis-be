using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class UserFavoriteService : Entity, IAudited
    {
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; }
        public string UserId { get; set; }
        public bool IsFavorite { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
