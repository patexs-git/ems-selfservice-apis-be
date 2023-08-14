using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSMobilityFillVacancy :Entity
    {
        public string RequestOrder { get; set; }
        public int? StatusId { get; set; }
        public virtual RequestStatus Status { get; set; }

        public string VacancyCode { get; set; }
        public string VacancyGrade { get; set; }
        public string VacancyJobTitleCode { get; set; }
        public string VacancyJobTitleEN { get; set; }
        public string VacancyJobTitleAR { get; set; }
        public Guid? RequestPendingOnId { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequesterName { get; set; }
        public string SectorCode { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string LocationCode { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public bool? HasFinancialImpact { get; set;}
        public string FutureManagerId { get;set; }
        public string FutureManagerName { get;set; }
        public DateTime? EffectiveDate { get; set; }
        public int? CandidateStatusCode { get; set; }
    }
}
