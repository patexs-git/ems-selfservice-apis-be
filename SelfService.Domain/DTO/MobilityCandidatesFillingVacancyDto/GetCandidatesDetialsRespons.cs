using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class GetCandidateDetialsRespons
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonIgnore]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("employeeAr")]
        public string EmployeeAr
        {
            get
            {
                return EmployeeId + " - " + EmployeeNameAr;
            }
        }
        [JsonIgnore]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("employeeEn")]
        public string EmployeeEn
        {
            get
            {
                return EmployeeId + " - " + EmployeeNameEn;
            }
        }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonIgnore]
        public string JobTitleEN { get; set; }
        [JsonIgnore]
        public string JobTitleAR { get; set; }
        [JsonProperty("jobTitlEn")]
        public string JobTitleEn
        {
            get
            {
                return JobCode + " - " + JobTitleEN;
            }
        }
        [JsonProperty("jobTitlAr")]
        public string JobTitleAr
        {
            get
            {
                return JobCode + " - " + JobTitleAR;
            }
        }
        [JsonProperty("sectorAr")]
        public string SectorEN { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorAR { get; set; }
        [JsonProperty("generalDepartmentEn")]
        public string GeneralDepartmentEN { get; set; }
        [JsonProperty("generalDepartmentAr")]
        public string GeneralDepartmentAR { get; set; }
        [JsonProperty("departmentEn")]
        public string DepartmentEN { get; set; }
        [JsonProperty("departmentAr")]
        public string DepartmentAR { get; set; }
        [JsonProperty("devisionEn")]
        public string DevisionEN { get; set; }
        [JsonProperty("devisionAr")]
        public string DevisionAR { get; set; }
        [JsonProperty("sectionEn")]
        public string SectionEN { get; set; }
        [JsonProperty("sectionAr")]
        public string SectionAR { get; set; }
        [JsonProperty("unitEn")]
        public string UnitEN { get; set; }
        [JsonProperty("unitAr")]
        public string UnitAR { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAR { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEN { get; set; }
        [JsonProperty("totaleScore")]
        public decimal TotaleScore { get; set; }
        [JsonProperty("mobilityIndex")]
        public decimal MobilityIndex { get; set; }
        [JsonProperty("specialCaseScore")]
        public decimal SpecialCaseScore { get; set; }
        [JsonProperty("seizureScore")]
        public decimal SeizureScore { get; set; }
        [JsonProperty("futureLocationAr")]
        public string FutureLocationAR { get; set; }
        [JsonProperty("futureLocationEn")]
        public string FutureLocationEN { get; set; }
        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }
        [JsonProperty("hireDate")]
        public DateTime HiringDate { get; set; }

        [JsonProperty("employeeCategoryEn")]
        public string CategoryEn { get; set; }
        [JsonProperty("employeeCategoryAr")]
        public string CategoryAr { get; set; }
        [JsonProperty("maritalStatusEn")]
        public string MaritalStatusEn { get; set; }
        [JsonProperty("maritalStatusAr")]
        public string MaritalStatusAr { get; set; }
    }
}
