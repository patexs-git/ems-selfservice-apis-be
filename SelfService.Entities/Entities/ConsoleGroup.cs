using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ConsoleGroup : Entity
    {      
        public string Code { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public List<ConsoleServiceGroup> ConsoleServiceGroups { get; set; } = new List<ConsoleServiceGroup>();
    }
}
