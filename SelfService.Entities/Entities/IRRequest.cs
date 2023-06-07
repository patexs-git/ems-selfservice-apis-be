using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Entities.Entities
{
   public class IRRequest
    {
        public Guid Id { get; set; }
        public string BusinessOwnerAR { get; set; }
        public string BusinessOwnerEn { get; set; }
        public string BusinessUnitAR { get; set; }
        public string BusinessUnitEn { get; set; }
        public string IRTitleAr { get; set; }
        public string IRTitleEN { get; set; }
        public string ChangeReasonAr { get; set; }
        public string ChangeReasonEn { get; set; }
        public string CurrentSituationAr { get; set; }
        public string CurrentSituationEn { get; set; }
        public string ProposedSolutionAr { get; set; }
        public string ProposedSolutionEn { get; set; }
        public string ChangeLevelAr { get; set; }
        public string ChangeLevelEn { get; set; }
        public string ImpactedApplicationAr { get; set; }
        public string ImpactedApplicationEn { get; set; }
        public string ImpactedDepartmentAr { get; set; }
        public string ImpactedDepartmentEn { get; set; }
        public string ImpactedProcessAr { get; set; }
        public string ImpactedProcessEn { get; set; }
        public string OperationalExcellenceAr { get; set; }
        public string OperationalExcellenceEn { get; set; }
        public string ChangeTypeAr { get; set; }
        public string ChangeTypeEn { get; set; }
        public string ChangeSubTypeAr{ get; set; }
        public string ChangeSubTypeEn{ get; set; }
        public string levelOfRiskAr{ get; set; }
        public string levelOfRiskEn{ get; set; }
        public string PriorityAr{ get; set; }
        public string PriorityEn{ get; set; }
        public string PriorityJustificationAr { get; set; }
        public string PriorityJustificationEn { get; set; } 
      
        
    }
}
