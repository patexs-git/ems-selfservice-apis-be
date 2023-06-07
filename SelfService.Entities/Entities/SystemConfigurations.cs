using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class SystemConfigurations : BaseEntity<int>
    {
        public string Key { get; set; }
        public string ValueEn { get; set; }
        public string ValueAr { get; set; }
    }
}
