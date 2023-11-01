using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSMobilityFillVacancyCandidate : Entity
    {
        public string RequestOrder { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string JobCode { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string LocationCode { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public string SectorCode { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string GeneralDepartmentCode { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public string DevisionCode { get; set; }
        public string DevisionEN { get; set; }
        public string DevisionAR { get; set; }
        public string SectionCode { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public string UnitCode { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string Qualification { get; set; }
        public string BirthDate { get; set; }
        public string HiringDate { get; set; }
        public string CategoryEn { get; set; }
        public string CategoryAr { get; set; }
        public string MaritalStatusEn { get; set; }
        public string MaritalStatusAr { get; set; }
        public int? Rank { get; set; }
        public bool? IsSelected { get; set; }
        public string UnSelectReason { get; set; }
        public decimal Score { get; set; }
        public decimal MobilityIndex { get; set; }
        public decimal SpecialCaseScore { get; set; }
        public decimal TotaleScore { get; set; }
        public Guid? EmsMobilityFillVacancyId { get; set; }    
        public virtual EMSMobilityFillVacancy EMSMobilityFillVacancies { get; set; }
        
    }
}
