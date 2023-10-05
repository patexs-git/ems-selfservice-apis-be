using Newtonsoft.Json;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmployeesJobVacanciesDTO
{
  public class JobVacanciesAndSmartMatchSetingDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Competency { get; set; }
        public string JobfamilyId { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public decimal Yearsofexperience { get; set; }
        public string Educations { get; set; }
        public string EducationNameAR { get; set; }
        public string EducationNameEN { get; set; }
        public string Incumbent { get; set; }
        public string JobTitleId { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string SectorId { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public string DevisionId { get; set; }
        public string DevisionIdEN { get; set; }
        public string DevisionIdAR { get; set; }
        public string SectionId { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public string UnitId { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string LocationId { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public int? RequestStatusId { get; set; }
        public bool JobFamily { get; set; }
        public bool YearsOfExperience { get; set; }
        public bool Education { get; set; }
        public bool IsCompetency { get; set; }
        public float CompetencyMatchPercentage { get; set; }
        public int NumOfCompetencyForMatching { get; set; }
      //  public string Educations { get; set; } 
       // public Educations EducationObject { get { return JsonConvert.DeserializeObject<Educations>(Educations); } set { EducationObject = JsonConvert.DeserializeObject<Educations>(Educations); } }
    }
}
