using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.UserDetails
{
    public class UserERPDto
    {
        [JsonProperty("fullNameEN")]
        public string FullNameEN { get; set; }

        [JsonProperty("fullNameAR")]
        public string FullNameAR { get; set; }

        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("salutationEN")]
        public string SalutationEN { get; set; }

        [JsonProperty("salutationAR")]
        public string SalutationAR { get; set; }

        [JsonProperty("maritalStatusEN")]
        public string MaritalStatusEN { get; set; }

        [JsonProperty("maritalStatusAR")]
        public string MaritalStatusAR { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("nationalityCode")]
        public string NationalityCode { get; set; }

        [JsonProperty("nationality")]
        public string Nationality { get; set; }

        [JsonProperty("secondNationality")]
        public string SecondNationality { get; set; }

        [JsonProperty("langCode")]
        public string LangCode { get; set; }

        [JsonProperty("langName")]
        public string LangName { get; set; }

        [JsonProperty("religionEN")]
        public string ReligionEN { get; set; }

        [JsonProperty("religionAR")]
        public string ReligionAR { get; set; }

        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }

        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }

        [JsonProperty("employeeMobileNum")]
        public string EmployeeMobileNum { get; set; }

        [JsonProperty("isFulltimeEmployee")]
        public bool IsFulltimeEmployee { get; set; }

        [JsonProperty("employeeStatusCode")]
        public string EmployeeStatusCode { get; set; }

        [JsonProperty("employeeStatusName")]
        public string EmployeeStatusName { get; set; }

        [JsonProperty("locationCode")]
        public string LocationCode { get; set; }

        [JsonProperty("locationName")]
        public string LocationName { get; set; }

        [JsonProperty("payScaleLevel")]
        public string PayScaleLevel { get; set; }

        [JsonProperty("hireDate")]
        public string HireDate { get; set; }

        [JsonProperty("positionEN")]
        public string PositionEN { get; set; }

        [JsonProperty("positionAR")]
        public string PositionAR { get; set; }

        [JsonProperty("departmentCode")]
        public string DepartmentCode { get; set; }

        [JsonProperty("departmentName")]
        public string DepartmentName { get; set; }

        [JsonProperty("divisionCode")]
        public string DivisionCode { get; set; }

        [JsonProperty("divisionName")]
        public string DivisionName { get; set; }

        [JsonProperty("businessUnitCode")]
        public string BusinessUnitCode { get; set; }

        [JsonProperty("businessUnitName")]
        public string BusinessUnitName { get; set; }

        [JsonProperty("lineMangerEmail")]
        public string LineMangerEmail { get; set; }

        [JsonProperty("lineManagerFullName")]
        public string LineManagerFullName { get; set; }

        [JsonProperty("lineManagerEmployeeId")]
        public string LineManagerEmployeeId { get; set; }
        [JsonProperty("EmployeeClass")]
        public string EmployeeClass { get; set; }
        [JsonProperty("ERPEmployeeId")]
        public string ERPEmployeeId { get; set; }
    }
}
