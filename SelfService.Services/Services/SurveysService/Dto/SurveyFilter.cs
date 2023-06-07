using System;
using ServiceStack.DataAnnotations;

namespace SelfService.Services.Services.SurveysService.Dto
{
  public  class SurveyFilter
    {
        public Guid? ServiceId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? RequestStatus { get; set; }
        public int? ServiceSurveyValue { get; set; }
        public string GrievanceType { get; set; }
    }
}
