using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmployeesJobVacanciesDTO
{
    public class SmartMatchEmpJobVacancyDto
    {
        public SmartMatchSetingDto SmartMatchSeting { get; set; }
        public EmpInfoForSmatMatchDto EmpInfoForSmatMatch { get; set; }
        public JobInfoForSmatMatchDto JobInfoForSmatMatch { get; set; }
    }

    public class SmartMatchSetingDto
    {
        public bool JobFamily { get; set; }
        public bool YearsOfExperience { get; set; }
        public bool Education { get; set; }
        public bool Competency { get; set; }
        public float CompetencyMatchPercentage { get; set; }
        public int NumOfCompetencyForMatching { get; set; }
    }

    public class EmpInfoForSmatMatchDto
    {
        public string JobfamilyId { get; set; }
        public decimal Yearsofexperience { get; set; }
        public List<CompetencyDto> Competency { get; set; }
        public Educations EducationLevels { get; set; }
    }

    public class JobInfoForSmatMatchDto
    {
        public string JobfamilyId { get; set; }
        public decimal Yearsofexperience { get; set; }
        public List<EducationAndExperience> EducationLevel { get; set; }
        public List<CompetencyDto> Competency { get; set; }
    }
}
