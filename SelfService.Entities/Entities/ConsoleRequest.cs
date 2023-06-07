using System;
using System.Collections.Generic;
using System.Linq;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ConsoleRequest : Entity
    {

        public string Code { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public Guid ConsoleServiceId { get; set; }
        public virtual ConsoleService ConsoleService { get; set; }
    }
}
