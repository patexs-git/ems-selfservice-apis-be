using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInInterviewStageService.Dto
{
    public class GetFilterAppsInInterviewStageResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("empIdEmpName")]
        public string Employee { get; set; }

        [JsonProperty("currentLevel1")]
        public string CurrentSectorDeputyShip { get; set; }

        [JsonProperty("currentLocation")]
        public string CurrentLocation { get; set; }

        [JsonProperty("recruiterNm")]
        public string RecruiterName { get; set; }

        [JsonProperty("dateOfInitaitingProcess")]
        public string DateOfInitaitingProcess { get; set; }

        //[JsonProperty("interviewStatus")]
        //public object JobApplicationInterviewDto { get; set; }
        [JsonProperty("interviewStatus")]
        public string InterviewStatus { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }

    class JobApplicationInterviewDto  {
        public DateTime TimeInterview { get; set; }
        public string UploadLink { get; set; }
        public string Description { get; set; }
        public Guid JobApplicationId { get; set; }
    }

}
