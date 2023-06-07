using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
   public class EmployeeProfileResponse
    {
        public string EmployeeCode { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public DateTime HiringDate { get; set; }
        public string Competency { get; set; }
        public int? JobfamilyId { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        public string EducationNameAR { get; set; }
        public string EducationNameEN { get; set; }
        public int? SectorId { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public int? GeneralDepartmentId { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public int? DevisionId { get; set; }
        public string DevisionIdEN { get; set; }
        public string DevisionIdAR { get; set; }
        public int? SectionId { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public int? UnitId { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }

    }
}
