using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto
{
    public class GetFilterJobApplicationsResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("codePosition")]
        public string Position { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("empId")]

        public string EmployeeId { get; set; }
        [JsonProperty("empName")]
        public string EmployeeName { get; set; }

        [JsonProperty("currentLevel1")]
        public string CurrentLevel1 { get; set; }
        
        [JsonProperty("currentLocation")]
        public string CurrentLocation { get; set; }

        [JsonProperty("dateOfApp")]
        public string DateOfApplication { get; set; }

        [JsonProperty("endingPostingDate")]
        public string EndingPostingDate { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }
}
