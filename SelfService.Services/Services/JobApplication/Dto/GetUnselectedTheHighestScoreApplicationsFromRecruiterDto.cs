using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class GetUnselectedTheHighestScoreApplicationsFromRecruiterDto
    {
        public Guid Id { get; set; }
        public string RequestOrder { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public double? InternalJobScoring { get; set; }
        public double? SpecialCaseScoring { get; set; }
        public double? TotalScore { get { return InternalJobScoring + SpecialCaseScoring; } }
        public bool? IsMatching { get; set; }
    }
}
