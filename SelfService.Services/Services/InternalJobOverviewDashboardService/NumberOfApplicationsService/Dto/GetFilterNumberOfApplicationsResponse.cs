using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfApplicationsService.Dto
{
    public class GetFilterNumberOfApplicationsResponse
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


        [JsonProperty("jobVacLocAr")]
        public string LocationAR { get; set; }


        [JsonProperty("jobVacLocEn")]
        public string LocationEN { get; set; }


        [JsonProperty("empId")]
        public string EmployeeCode { get; set; }

        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }


        [JsonProperty("curSectorAr")]
        public string CurrentSectorAr { get; set; }

        [JsonProperty("curSectorEn")]
        public string CurrenSectorEn { get; set; }



        [JsonProperty("curLocationAr")]
        public string CurrentLocationAr { get; set; }

        [JsonProperty("curLocationEn")]
        public string CurrentLocationEn { get; set; }



        [JsonProperty("dateOfJobAppCrtion")]
        public string JobAppCreatedDate { get; set; }



        [JsonProperty("endingPostingDate")]
        public string JobVacEndingPostingDate { get; set; }


        [JsonProperty("statusId")]
        public int? StatusId { get; set; }

        [JsonProperty("statusCode")]
        public string StatusCode { get; set; }
        [JsonProperty("statusEn")]
        public string StatusEn { get; set; }
        [JsonProperty("statusAr")]
        public string StatusAr { get; set; }

    }
}
