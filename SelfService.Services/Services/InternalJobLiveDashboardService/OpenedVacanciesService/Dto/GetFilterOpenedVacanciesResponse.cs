using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto
{
    public class GetFilterOpenedVacanciesResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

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
        //// lookups 
        //[JsonProperty("jobFamilyId")]
        //public int jobFamilyID { get; set; }
        //[JsonProperty("jobFamilyEn")]
        //public string jobFamilyEn { get; set; }
        //[JsonProperty("jobFamilyAr")]
        //public string jobFamilyAr { get; set; }
        //[JsonProperty("locationId")]
        //public int LocationId { get; set; }
        //[JsonProperty("locationEn")]
        //public string LocationEn { get; set; }
        //[JsonProperty("locationAr")]
        //public string LocationAr { get; set; }
        //[JsonProperty("sectorId")]
        //public int SectorId { get; set; }
        //[JsonProperty("sectorEn")]
        //public string SectorEn { get; set; }
        //[JsonProperty("sectorAr")]
        //public string SectorAr { get; set; }
    }
}
