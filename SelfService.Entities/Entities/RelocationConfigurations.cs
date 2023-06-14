using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
   public class RelocationConfigurations : Entity, IAudited
    {
        public float? Longitude { get; set; }
        public float? Latitude { get; set; }
        public float? Percentage { get; set; }
        public float? MinSalary { get; set; }
        public float? MaxsSlary { get; set; }
        public string LocationCode { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public string PositionCode { get; set; }
        public string PositionEN { get; set; }
        public string PositionAR { get; set; }
        public string Discription { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
