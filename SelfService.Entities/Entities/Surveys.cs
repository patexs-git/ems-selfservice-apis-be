using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Surveys : Entity , IAudited
    {
        public string SurveyId { get; set; }
        public Guid? RequestId { get; set; }
        public string RequestOrder { get; set; }
        public long SurveyNumber { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceNameAr { get; set; }
        public string DisplayServiceNameEn { get; set; }
        public string DisplayServiceNameAr { get; set; }
        public string SendToEmail { get; set; }
        public string SendToNameEn { get; set; }
        public string SendToNameAr { get; set; }
        public bool IsSubmitted { get; set; }
        public bool ServiceSurveyValue { get; set; }
        public int GaztSurveyValue { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string SubmittedSurveyEn { get; set; }
        public string SubmittedSurveyAr { get; set; }
        public Guid? SurveyFormId { get; set; }
        public int? StatusId { get; set; }
        public bool IsSent { get; set; }
        public virtual SurveysStatus Status { get; set; }
        public virtual SurveysForms SurveyForm { get; set; }
        public virtual Request Request { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
