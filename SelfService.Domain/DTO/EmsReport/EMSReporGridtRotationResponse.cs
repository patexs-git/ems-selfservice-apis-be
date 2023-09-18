using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReporGridtRotationResponse
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
        [JsonProperty("requestDate")]
        public DateTime? RequestDate { get; set; }
        [JsonProperty("employeeCode")]
        public string EmployeeCode { get; set; }
        [JsonProperty("rotationPeriod")]
        public string RotationPeriod { get; set; }
        [JsonProperty("currentPort")]
        public string CurrentPort { get; set; }
        [JsonProperty("newPort")]
        public string NewPort { get; set; }
        [JsonProperty("requestStatusEn")]
        public string StatusEn { get; set; }
        [JsonProperty("requestStatusAr")]
        public string StatusAr { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAr { get; set; }
        [JsonProperty("effectiveDate")]
        public DateTime EffectiveDate { get; set; }
        [JsonProperty("coStatus")]
        public string StatusCode { get; set; }
    }
}