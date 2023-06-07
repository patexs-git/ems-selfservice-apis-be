using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Domain.DTO.Service;

namespace SelfService.Domain.DTO.Surveys
{
    public class SurveysStatisticsDto
    {
        public StatusObjectDto Approved { get; set; }
        public StatusObjectDto Pending { get; set; }
        public StatusObjectDto Rejected { get; set; }
    }
    public class SurveyStatisticsResponse
    {
        public long TotalSurveysCount { get; set; }
        public Double TotalServiceSatisfaction { get; set; }
        public string ServiceNameCode { get; set; }
        public Double TotalIjusoorSatisfaction { get; set; }
        public long CompletedSurveys { get; set; }
        public long CompletedOverallSurveys { get; set; }
        public List<StatusBreakDownDto> SurveysBreakDown { get; set; }
    }
}
