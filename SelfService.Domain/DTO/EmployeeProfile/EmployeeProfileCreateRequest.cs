using Newtonsoft.Json;
using SelfService.Domain.DTO.JobVacancy;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Domain.DTO.EmployeeProfile
{
    public class EmployeeProfileBPMModel
    {
        [JsonProperty("data")]
        public EmployeeProfileAddOrEditDto Data { get; set; }
    }
  public  class EmployeeProfileAddOrEditDto
    {
        [JsonIgnore]
        public string Id { get; set; }
        [JsonProperty("empCode")]
        public string EmployeeCode { get; set; }
        [JsonProperty("enEmpFullName")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("arEmpFullName")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("empEmail")]
        public string EmployeeEmail { get; set; }
        [JsonProperty("hiringDate")]
        public DateTime HiringDate { get; set; }
        [JsonProperty("competency")]
        public List<CompetencyRequest> CompetencyReq { get; set; }
        [JsonIgnore]
        public string Competency { get; set; }
        [JsonProperty("education")]
        public Educations Education { get; set; }

        [JsonIgnore]
        public string Educations
        {
            get
            {
                return JsonConvert.SerializeObject(Education);
            }
        }

        [JsonProperty("sectorCod")]
        public string SectorCode { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEN { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAR { get; set; }
        [JsonProperty("generalDepartmentCode")]
        public string GeneralDepartmentCode { get; set; }
        [JsonProperty("generalDepartmentEn")]
        public string GeneralDepartmentEN { get; set; }
        [JsonProperty("generalDepartmentAr")]
        public string GeneralDepartmentAR { get; set; }
        [JsonProperty("departmentCode")]
        public string DepartmentCode { get; set; }
        [JsonProperty("departmentEn")]
        public string DepartmentEN { get; set; }
        [JsonProperty("departmentAr")]
        public string DepartmentAR { get; set; }
        [JsonProperty("divisionCode")]
        public string DevisionCode { get; set; }
        [JsonProperty("divisionEn")]
        public string DevisionEN { get; set; }
        [JsonProperty("divisionAr")]
        public string DevisionAR { get; set; }
        [JsonProperty("sectionCode")]
        public string SectionCode { get; set; }
        [JsonProperty("sectionEn")]
        public string SectionEN { get; set; }
        [JsonProperty("sectionAr")]
        public string SectionAR { get; set; }
        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }
        [JsonProperty("unitEn")]
        public string UnitEN { get; set; }
        [JsonProperty("unitAr")]
        public string UnitAR { get; set; }
        [JsonIgnore]
        public string PreviousPositionAR { get; set; }
        [JsonIgnore]
        public string PreviousPositionEN { get; set; }
        [JsonIgnore]
        public string PreviousSectorAR { get; set; }
        [JsonIgnore]
        public string PreviousSectorEN { get; set; }
        [JsonIgnore]
        public string PreviousLocationAR { get; set; }
        [JsonIgnore]
        public string PreviousLocationEN { get; set; }
  
        [JsonProperty("payGradeCode")]
        public string PayGradeCode { get; set; }

        [JsonProperty("payGradeAr")]
        public string PayGradeAr { get; set; }

        [JsonProperty("payGradeEn")]
        public string PayGradeEn { get; set; }
        [JsonProperty("major")]
        public string Major { get; set; }
        [JsonIgnore]
        public string Qualification { get; set; }
        [JsonProperty("locationCode")]
        public string LocationCode { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEn { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAr { get; set; }
        [JsonProperty("certificates")]
        public List<Certificate> CertificatesList { get; set; }
        [JsonIgnore]
        public string Certificates { get { return JsonConvert.SerializeObject(CertificatesList); } set { Certificates = JsonConvert.SerializeObject(CertificatesList); } }

        [JsonIgnore]
        public int? GenderCode { get; set; }
        [JsonIgnore]
        public string GenderEn { get; set; }
        [JsonIgnore]
        public string GenderAr { get; set; }
        [JsonIgnore]
        public string NationalityCode{ get; set; }
        [JsonIgnore]
        public string NationalityEn { get; set; }
        [JsonIgnore]
        public string NationalityAr { get; set; }
        [JsonIgnore]
        public string Phone { get; set; }

        [JsonIgnore]
        public string ManagerCode { get; set; }
        [JsonIgnore]
        public string ManagerEmail { get; set; }
       
        [JsonProperty("positioncode")]
        public string PositionCode { get; set; }
        [JsonProperty("positionStartDate")]
        public DateTime PositionStartDate { get; set; }
        [JsonProperty("positionNameAr")]
        public string PositionNameAr { get; set; }
        [JsonProperty("positionNameEn")]
        public string PositionNameEn { get; set; }
        [JsonProperty("jobfamilyCode")]
        public string JobfamilyCode { get; set; }
        [JsonProperty("jobfamilyEN")]
        public string JobfamilyEN { get; set; }
        [JsonProperty("jobfamilyAR")]
        public string JobfamilyAR { get; set; }
        [JsonProperty("TotalYearsOfExperience")]
        public decimal TotalYearsOfExperience { get; set; }
        //public decimal TotalYearsOfExperience
        //{
        //    get
        //    {
        //        if (EducationAndExperience != null && EducationAndExperience.Any())
        //            return EducationAndExperience.Sum(x => x.YearsOfExperience);
        //        else
        //            return 0;
        //    }
        //}
    }
}
