using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmployeesJobVacanciesDTO
{
   public class EmployeesJobVacanciesBridgDto
    {
        public Guid Id { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public DateTime HiringDate { get; set; }
        public string Competency { get; set; }
        public string JobfamilyId { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        public string EducationNameAR { get; set; }
        public string EducationNameEN { get; set; }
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
        public string JobTitleId { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public Guid? JobVacancyId { get; set; }
        public bool? IsMatching { get; set; }
        public Guid? EmpJobVacancyId { get; set; }
        
    }
}
