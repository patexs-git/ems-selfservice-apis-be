using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService.Dto
{
    public class ExcelAverageTimeOfClosingPositionsResponse
    {
        //[JsonProperty("codVac")]
        //public string Code { get; set; }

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


        [JsonProperty("jobAppStatusFilled")]
        public string Status { get; set; }  


        [JsonProperty("totlNumOfDays")]
        public int TotalNumberOfDays { get; set; }


        [JsonProperty("closPostingDate")]
        public string JobVacancyCloseDate { get; set; }


        [JsonProperty("vacSts")]
        public string RequestStatus { get; set; }

     
    }
}
