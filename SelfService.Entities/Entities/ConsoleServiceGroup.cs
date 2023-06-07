using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ConsoleServiceGroup : Entity
    {
        public Guid ConsoleServiceId { get; set; }
        public virtual ConsoleService ConsoleService { get; set; }
        public Guid ConsoleGroupId { get; set; }
        public virtual ConsoleGroup ConsoleGroup { get; set; }
        public List<ConsoleUserService> ConsoleUserServices { get; set; } = new List<ConsoleUserService>();
        

    }
}
