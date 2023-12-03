using System;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class GetJobVacancyDetailsDto
    {
        public Guid Id { get; set; }
        public string RequestOrder { get; set; }
        public bool? Assessment { get; set; }
        public bool? Interview { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public string Company { get; set; }
        public string Competency { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        public string EducationNameAR { get; set; }
        public string EducationNameEN { get; set; }
        public string JobStatusEn { get; set; }//++
        public string JobStatusAr { get; set; }//++
        public string Incumbent { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string Employeeclass { get; set; }
        public int RegularOrTemporary { get; set; }
        public int Grade { get; set; }
        public string FTE { get; set; }
        public bool ToBeRecruited { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public string DevisionIdEN { get; set; }
        public string DevisionIdAR { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public string Costcentre { get; set; }
        public bool MultipleIncumbentAllowed { get; set; }
        public bool BudgetedPosition { get; set; }
        public string PositionCriticality { get; set; }
        public int StandardWeeklyHours { get; set; }
        public int CriticalityScore { get; set; }
        public string JobRequisition { get; set; }
        public string Notes { get; set; }
        public string Comment { get; set; }
        public string Discription { get; set; }
        public string Hirelevelposition { get; set; }
        public string Minsalary { get; set; }
        public string Maxsalary { get; set; }
        public string PendingOnCode { get; set; }
        public string SlaStatusEN { get; set; }
        public string SlaStatusAR { get; set; }
        public DateTime? StartDatePosting { get; set; }
        public DateTime? EndDatePosting { get; set; }
        public DateTime? ClosingDate { get; set; }
        public int NumberOfDays { get; set; }
    }
}
