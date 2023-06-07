using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class SurveysForms : Entity
    {
        public string FormEn { get; set; }
        public string FormAr { get; set; }
        //public Guid? ServiceId { get; set; }
        public virtual ICollection<Surveys> Surveys { get; set; } = new Collection<Surveys>();

    }
}
