using System;
using System.Collections.Generic;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ConsoleService : Entity
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public List<ConsoleRequest> ConsoleRequests { get; set; } = new List<ConsoleRequest>();
        public List<ConsoleServiceGroup> ConsoleServiceGroups { get; set; } = new List<ConsoleServiceGroup>();
 

    }
}
