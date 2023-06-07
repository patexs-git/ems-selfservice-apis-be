using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class SurveysStatus : BaseEntity<int>
    {
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public virtual ICollection<Surveys> Surveys { get; set; } = new Collection<Surveys>();
    }
}
