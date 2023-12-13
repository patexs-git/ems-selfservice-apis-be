using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSRotationRequest : Entity
    {
        public DateTime EffectiveDate { get; set; }
        public string Description { get; set; }

        public string RequestType { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string RotationPeriodType { get; set; }
        public int? NumberOfEmployees { get; set; }

        public bool? IsGovernorApprove { get; set; }

        public Guid? EMSRotationPlanPreparationId { get; set; }
        public virtual EMSRotationPlanPreparation EMSRotationPlanPreparation { get; set; }

        public string RequestOrder { get; set; }
        public Guid RequestId { get; set; }
        public Request Request { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedByEmpId { get; set; }
        public string CreatedByEmpEmail { get; set; }
        public DateTime ModifiedDate { get; set; }

        public string Errors { get; set; }
        public RotationStatus RotationStatusId { get; set; }

        public int? RequestStatusId { get; set; }
        public virtual RequestStatus RequestStatus { get; set; }

        public Guid? RequestPendingOnId { get; set; }
        public virtual RequestPendingOn RequestPendingOn { get; set; }

        public virtual ICollection<EMSRotationCandidate> EMSRotationCandidates { get; set; }
        public virtual ICollection<EMSCandidateRotationExtension> EMSCandidateRotationExtensions { get; set; }
    }
}
