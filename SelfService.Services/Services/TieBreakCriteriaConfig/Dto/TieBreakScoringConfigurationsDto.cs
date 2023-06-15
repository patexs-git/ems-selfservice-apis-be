using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TieBreakCriteriaConfig.Dto
{
    public class TieBreakScoringConfigurationsDto
    {
        public MainPercentageTieBreakCriteriaConfig mainPercentageTieBreakCriteriaConfig { get; set; }
        public List<LevelEducation> levelEducation { get; set; }
        public List<YearsExperience> yearsExperience { get; set; }
    }


    public class Education
    {
        public string id { get; set; }
        public string nameAr { get; set; }
        public string nameEn { get; set; }
        public string sapId { get; set; }
        public string hierarchyId { get; set; }
    }

    public class LevelEducation
    {
        public Education education { get; set; }
        public int points { get; set; }

    }

    public class MainPercentageTieBreakCriteriaConfig
    {
        public int totalYearsExperience { get; set; }
        public int averagePerformanceInTheLastTwoYears { get; set; }
        public int levelEducationPercentage { get; set; }
    }



    public class YearsExperience
    {
        public int fromYear { get; set; }
        public int toYear { get; set; }
        public double points { get; set; }
    }


}
