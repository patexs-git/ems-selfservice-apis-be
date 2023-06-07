
using System.Collections.Generic;

namespace SelfService.Services.Services.SurveysService.Dto
{
   public class SurveyStatisticsDto
    {
        public string TotalCount { get; set; }
        public string ActiveCount { get; set; }
        public string SubmittedCount { get; set; }
        public string SubmittedOverallSurveysCount { get; set; }
        public string ExpiredCount { get; set; }

        public SurveyStatisticsCountsDto ExcellentServiceSatisfaction { get; set; }
        public SurveyStatisticsCountsDto GoodServiceSatisfaction { get; set; }
        public SurveyStatisticsCountsDto AverageServiceSatisfaction { get; set; }
        public SurveyStatisticsCountsDto PoorServiceSatisfaction { get; set; }
        public SurveyStatisticsCountsDto VeryPoorServiceSatisfaction { get; set; }





    }
}
