using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ConsoleUserService : Entity
    {
        public string UserId { get; set; }
        public Guid ConsoleServiceGroupId { get; set; }
        public virtual ConsoleServiceGroup ConsoleServiceGroup { get; set; }
       
    }
}
