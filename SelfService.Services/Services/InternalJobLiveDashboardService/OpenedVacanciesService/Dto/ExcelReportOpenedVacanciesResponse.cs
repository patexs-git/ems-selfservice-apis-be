using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto
{
    public class ExcelReportOpenedVacanciesResponse
    {

        [JsonProperty("codePosition")]
        public string Position { get; set; }
        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; } 
        [JsonProperty("generalDepartment")]
        public string GeneralDepartment { get; set; } 
        [JsonProperty("department")]
        public string Department { get; set; } 
        [JsonProperty("startDate")]
        public string StartDate { get; set; } 
        [JsonProperty("location")]
        public string Location { get; set; } 
    }
}
