using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.ApplicantsAverageTimeOfServiceInZatcaService.Dto
{
    public class GetFilterApplicantsAvgTimeOfServiceInZatcaResponse
    {
        [JsonProperty("id")]
        public Guid id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }

        [JsonProperty("empCode")]
        public string EmployeeCode { get; set; }

        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }


        [JsonProperty("curEmpSectorAr")]
        public string CurrentEmployeeSectorAr { get; set; }

        [JsonProperty("curEmpSectorEn")]
        public string CurrentEmployeeSectorEn { get; set; }



        [JsonProperty("curEmpLocationAr")]
        public string CurrentEmployeeLocationAr { get; set; }

        [JsonProperty("curEmpLocationEn")]
        public string CurrentEmployeeLocationEn { get; set; }


        [JsonProperty("dateOfJobAppCrtion")]
        public string JobApplicationCreatedDate { get; set; }

        [JsonProperty("timeOfSerInZatca")]
        public int TimeOfServiceInZatca { get; set; }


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


        [JsonProperty("vacSts")]
        public string RequestStatus { get; set; }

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
