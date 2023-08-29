using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{

    public class EmployeeEmployeesByFilte
    {
        [JsonProperty("userid")]
        public string UserId { get; set; }
        [JsonProperty("defaultfullname")]
        public string Name { get; set; }
        [JsonProperty("position")]
        public string Position { get; set; }
        [JsonProperty("jobcode")]
        public string JobCode { get; set; }
        [JsonProperty("positionname")]
        public string PositionName { get; set; }
        [JsonProperty("paygrade")]
        public string PayGrade { get; set; }
        [JsonProperty("payscalelevel")]
        public string PayscaleLevel { get; set; }
        [JsonProperty("paygradename")]
        public string PayGradeName { get; set; }
        [JsonProperty("location")]
        public string LocationCode { get; set; }
        [JsonProperty("locationname")]
        public string LocationName { get; set; }
        [JsonProperty("company")]
        public string Company { get; set; }
        [JsonProperty("companyname")]
        public string CompanyName { get; set; }
        [JsonProperty("businessunit")]
        public string SectorCode { get; set; }
        [JsonProperty("businessunitname")]
        public string SectorName { get; set; }
        [JsonProperty("division")]
        public string GeneralDepartmentCode { get; set; }
        [JsonProperty("divisionname")]
        public string GeneralDepartmentName { get; set; }
        [JsonProperty("department")]
        public string Department { get; set; }
        [JsonProperty("level4")]
        public string Division { get; set; }
        [JsonProperty("level5")]
        public string Section { get; set; }
        [JsonProperty("level6")]
        public string Unit { get; set; }
        [JsonProperty("companyentrydate")]
        public DateTime? CompanyEntryDate { get; set; }
        [JsonProperty("city")]
        public string City { get; set; }
        [JsonProperty("zatcaexperince")]
        public string ZatcaExperince { get; set; }
        [JsonProperty("departmentname")]
        public string DepartmentName { get; set; }
        [JsonProperty("level4name")]
        public string DivisionName { get; set; }
        [JsonProperty("level5name")]
        public string SectionName { get; set; }
        [JsonProperty("level6name")]
        public string UnitName { get; set; }
    }

    public class GetEmployeesByFilteResponse
    {
        [JsonProperty("Employees")]
        public List<EmployeeEmployeesByFilte> Employees { get; set; }
        [JsonProperty("numEmployeesSelected")]
        public int NumEmployeesSelected { get; set; }
    }




}
