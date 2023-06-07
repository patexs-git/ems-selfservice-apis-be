using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TaskAction : Entity
    {
        public Guid TaskId { get; set; }
        public Guid ActionId { get; set; }
        public virtual Action Action { get; set; }
        public virtual Task Task { get; set; }
    }
}
