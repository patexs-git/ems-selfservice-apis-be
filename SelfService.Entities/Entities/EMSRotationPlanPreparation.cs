using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSRotationPlanPreparation : BaseEntity<Guid>
    {
        public string RotationType { get; set; }
        public string EMSRotationPlanPreparationDetails { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string CreatedById { get; set; }

        public string EmployeeExemptionIds { get; set; }//jsonString

        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileId { get; set; }
        public string RotationPlanPreparationConfig { get; set; }

        public Guid? EMSMobilityEngineConfigurationId { get; set; }
        public virtual EMSMobilityEngineConfiguration EMSMobilityEngineConfiguration { get; set; }

        public Guid? EMSMobilityIndexConfigurationId { get; set; }
        public virtual EMSMobilityIndexConfiguration EMSMobilityIndexConfiguration { get; set; }

        public Guid? EMSGeneralConfigurationId { get; set; }
        public virtual EMSGeneralConfiguration EMSGeneralConfiguration { get; set; }

        public virtual EMSRotationRequest EMSRotationRequest { get; set; }
    }
}
