using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class RequestValidation:Entity
    {
        public string Form_Name { get; set; }
        public string Form_Type { get; set; }
        public string Form_Validation { get; set; }
        public DateTime Created_Date { get; set; }= DateTime.Now;
        public DateTime Modification_Date { get; set; } = DateTime.Now;
    }
}
