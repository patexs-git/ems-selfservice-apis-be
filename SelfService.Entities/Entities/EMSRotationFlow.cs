using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSRotationFlow: Entity
    {
        public DateTime EffectiveDate { get; set; }
        public int RotationPeriodType { get; set; }
        public string RequestOrder { get; set; }
        public Guid RequestId { get; set; }
        public Request Request { get; set; }
        public virtual ICollection<EmsRotationCandidateDestination> EmsRotationCandidateDestinations { get; set; }
        public virtual ICollection<EmsRotationCandidateOriginal> EmsRotationCandidateOriginals { get; set; }
        public string GradeEn { get; set; }
        public bool? HasFinanicalImpact { get; set; }
    }
}
