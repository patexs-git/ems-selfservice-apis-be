using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.AppsInHandoverRequestDto
{
   public class AppsInHandoverResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("empNameWithCod")]
        public string EmployeeWithCod { get; set; }
        [JsonProperty("currentPosition")]
        public string CurrentPosition { get; set; }
        [JsonProperty("currentLevel1")]
        public string CurrentSectorDeputyShip { get; set; }
        [JsonProperty("currentLevel2")]
        public string CurrentGeneralDepartment { get; set; }
        [JsonProperty("currentLocation")]
        public string CurrentLocation { get; set; }
        [JsonProperty("futurePosition")]
        public string FuturePosition { get; set; }
        [JsonProperty("futureLevel1")]
        public string FutureSectorDeputyShip { get; set; }
        [JsonProperty("futureLevel2")]
        public string FutureGeneralDepartment { get; set; }
        [JsonProperty("futureLocation")]
        public string FutureLocation { get; set; }
        [JsonProperty("CurrentWith")]
        public string CurrentWith { get; set; }
        [JsonProperty("handoverDate")]
        public string HandoverDate { get; set; }
    }
}
