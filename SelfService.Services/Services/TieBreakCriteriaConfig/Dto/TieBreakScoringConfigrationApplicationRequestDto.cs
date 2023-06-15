using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TieBreakCriteriaConfig.Dto
{
    public class TieBreakScoringConfigrationApplicationRequestDto
    {
        public Weightage weightage { get; set; }
        public List<EducationLevel> educationLevel { get; set; }
        public List<TenureInZatca> tenureInZatca { get; set; }
    }

    public class EducationLevel
    {
        public string nameEn { get; set; }
        public string points { get; set; }
        public string sapId { get; set; }
        public string hierarchyId { get; set; }
    }



    public class TenureInZatca
    {
        public string fromYear { get; set; }
        public string toYear { get; set; }
        public string points { get; set; }
    }

    public class Weightage
    {
        public string educationLevel { get; set; }
        public string tenureInZatca { get; set; }
        public string averagePerformanceInLastTwoYears { get; set; }
    }


}
