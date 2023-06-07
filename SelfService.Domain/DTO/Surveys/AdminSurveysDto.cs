using System;


namespace SelfService.Domain.DTO.Surveys
{
    public class AdminSurveysDto
    {
        public string SurveyNumber { get; set; }
        public Guid SurveyId { get; set; }
        public string RequestType { get; set; }
        public EmployeeData SendTo { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public SurveyStatusDto Status { get; set; }
        public string ServiceIcon { get; set; }
    }
}
