using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobOverviewDashboardService.NumberOfPositionsFilledUsingJobPostingService.Dto
{
    public class GetFilterPositionsFilledUsingJobPostingResponse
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

        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }


        [JsonProperty("prevEmpJobTitlAr")]
        public string PreviousEmployeeJobTitlAr { get; set; }

        [JsonProperty("prevEmpJobTitlEn")]
        public string PreviousEmployeeJobTitlEn { get; set; }


        [JsonProperty("prevEmpSectorAr")]
        public string PreviousEmployeeSectorAr { get; set; }

        [JsonProperty("prevEmpSectorEn")]
        public string PreviousEmployeeSectorEn { get; set; }


        [JsonProperty("prevEmpLocationEn")]
        public string PreviousEmployeeLocationEn { get; set; }

        [JsonProperty("prevEmpLocationAr")]
        public string PreviousEmployeeLocationAr { get; set; }


        [JsonProperty("efctivDate")]
        public string EffectiveDate { get; set; }

        [JsonProperty("vacSts")]
        public string RequestStatus { get; set; }

        [JsonProperty("stsCode")]
        public string StatusCode { get; set; }
    }
}
