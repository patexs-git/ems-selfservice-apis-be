using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ServiceAvailability : Entity 
    {
        public Guid ServiceId { get; set; }
        public string MessageAr { get; set; }
        public string MessageEn { get; set; }
        public string Image { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
    }
}
