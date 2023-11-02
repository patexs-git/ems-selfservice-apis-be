using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfJobsPostedService.Dto
{
    public class GetFilterNumberOfJobsPostedResponse
    {
        [JsonProperty("id")]
        public Guid id { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("posAr")]
        public string JobTitleAR { get; set; }

        [JsonProperty("posEn")]
        public string JobTitleEN { get; set; }

        [JsonProperty("jobVacSectorAr")]
        public string SectorAR { get; set; }

        [JsonProperty("jobVacSectorEn")]
        public string SectorEN { get; set; }

        [JsonProperty("generalDepAr")]
        public string GeneralDepartmentAr { get; set; }

        [JsonProperty("generalDepEn")]
        public string GeneralDepartmentEn { get; set; }

        [JsonProperty("deptAr")]
        public string DepartmentAr { get; set; }

        [JsonProperty("deptEn")]
        public string DepartmentEn { get; set; }


        [JsonProperty("jobVacLocAr")]
        public string LocationAR { get; set; }

        [JsonProperty("jobVacLocEn")]
        public string LocationEN { get; set; }


        [JsonProperty("hrbpName")]
        public string HRBPName { get; set; }

        [JsonProperty("pstStatsAr")]
        public string PostingStatusAr { get; set; }

        [JsonProperty("pstStatsEn")]
        public string PostingStatusEn { get; set; }


        [JsonProperty("strDtPsting")]
        public string StartDatePosting { get; set; }

        [JsonProperty("endDtPsting")]
        public string EndDatePosting { get; set; }

        [JsonProperty("vacSts")]
        public string RequestStatus { get; set; }

        [JsonProperty("stsCode")]
        public string StatusCode { get; set; }

        [JsonProperty("hiringManNameEn")]
        public string HiringManNameEn { get; set; }
        [JsonProperty("hiringManNameAr")]
        public string HiringManNameAr { get; set; }

    }
}
