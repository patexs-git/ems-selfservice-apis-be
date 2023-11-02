using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.AverageTimeOfClosingPositionsService.Dto
{
    public class GetFilterAverageTimeOfClosingPositionsResponse
    {
        [JsonProperty("id")]
        public Guid id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }
        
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



        [JsonProperty("jobAppStatusFilledEn")]
        public string JobAppStatusFilledEn { get; set; }  //need to revisit and handlit if this job is filled of people or no and i think it will come from flag in job app
        [JsonProperty("jobAppStatusFilledAr")]
        public string JobAppStatusFilledAr { get; set; }  //need to revisit and handlit if this job is filled of people or no and i think it will come from flag in job app


        [JsonProperty("totlNumOfDays")]
        public int TotalNumberOfDays { get; set; }


        [JsonProperty("closPostingDate")]
        public string JobVacancyCloseDate { get; set; }


        [JsonProperty("vacSts")]
        public string RequestStatus { get; set; }

        [JsonProperty("statusCode")]
        public string StatusCode { get; set; }

        [JsonProperty("statusId")]
        public int? StatusId { get; set; }

        [JsonProperty("statusEn")]
        public string StatusEn { get; set; }
        [JsonProperty("statusAr")]
        public string StatusAr { get; set; }



    }
}
