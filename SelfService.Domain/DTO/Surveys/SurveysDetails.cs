using System;

namespace SelfService.Domain.DTO.Surveys
{
    public class SurveysDetails
    {
        public object SubmittedForm { get; set; }
        public EmployeeData SubmittedBy { get; set; }
        public string SurveyNumber { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ServiceName { get; set; }
        public string RequestOrder { get; set; }
    }
}
