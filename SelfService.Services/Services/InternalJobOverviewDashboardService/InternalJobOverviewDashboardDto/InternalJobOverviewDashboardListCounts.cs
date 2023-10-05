using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using static ClosedXML.Excel.XLPredefinedFormat;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.InternalJobOverviewDashboardDto
{
    public class InternalJobOverviewDashboardListCounts
    {     
        
        [JsonProperty("jobAppCount")]
        public int JobApplicationsCount { get; set; }

        [JsonProperty("jobPstedCount")]
        public int JobPostedCount { get; set; }


        [JsonProperty("closedPositionspCount")]
        public int ClosedPositions { get; set; }

        [JsonProperty("filledPositionsCount")]
        public int FilledPositions { get; set; }

        [JsonProperty("avrgTimClos")]
        public int AverageTimeOfClosingPosition { get; set; }

        [JsonProperty("applicantsAvgYearsOfExpCount")]
        public decimal ApplicantsAverageYearsOfExperience { get; set; }

        [JsonProperty("timeOfServiceInZatca")]
        public int TimeOfServiceInZatcaCount { get; set; }

        [JsonProperty("totlNumOfAppRejectedByBusCount")]
        public int TotalNumberOfApplicationsRejectedByBusinessCount { get; set; }

        [JsonProperty("totlNumOfAppRejectedByCurManagerCount")]
        public int TotalNumberOfApplicationsRejectedByCurrentManagerCount { get; set; }

        [JsonProperty("totalNumOfAppPerCurSectorCount")]
        public int TotalNumberOfApplicationPerCurrentSectorCount { get; set; }

        [JsonProperty("totalNumOfAppPerCurLocationCount")]
        public int TotalNumberOfApplicationPerCurrentLocationCount { get; set; }

        [JsonProperty("totalNumOfAppPerFutrSectorCount")]
        public int TotalNumberOfApplicationPerFutureSectorCount { get; set; }

        [JsonProperty("totalNumOfAppPerFutrLocationCount")]
        public int TotalNumberOfApplicationPerFutureLocationCount { get; set; }

        
                 
    }
}
