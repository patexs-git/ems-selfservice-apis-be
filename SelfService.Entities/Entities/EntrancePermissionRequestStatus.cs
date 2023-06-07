using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EntrancePermissionRequestStatus : BaseEntity<int>
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string StatusCode { get; set; }
        public string StatusColor { get; set; }
    }
}