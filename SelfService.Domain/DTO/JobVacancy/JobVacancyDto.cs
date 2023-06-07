using Newtonsoft.Json;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.JobVacancy
{
  public  class JobVacancyAddOrUpdateDto
    {
        [JsonIgnore]
        public string Id { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("startDate")]
        public DateTime StartDate { get; set; }
        [JsonProperty("company")]
        public string Company { get; set; }
        [JsonProperty("competency")]
        public List<CompetencyRequest> CompetencyReq { get; set; }
        [JsonIgnore]
        public string Competency { get; set; }
        [JsonProperty("jobfamilyCode")]
        public string JobfamilyCode { get; set; }
        [JsonProperty("jobfamilyEn")]
        public string JobfamilyEN { get; set; }
        [JsonProperty("jobfamilyAr")]
        public string JobfamilyAR { get; set; }
       
        [JsonProperty("slaStatusCode")]
        public string SlaStatusCode { get; set; }
        [JsonProperty("slaStatusEn")]
        public string SlaStatusEN { get; set; }
        [JsonProperty("slaStatusAr")]
        public string SlaStatusAR { get; set; }
        [JsonProperty("yearsofexperience")]
        public int Yearsofexperience { get; set; }
        [JsonProperty("education")]
        public Educations Education { get; set; }
        [JsonIgnore]
        public string Educations { get { return JsonConvert.SerializeObject(Education); } set { Educations = JsonConvert.SerializeObject(Education); } }
        [JsonProperty("incumbent")]
        public string Incumbent { get; set; }
        [JsonProperty("jobTitleCode")]
        public string JobTitleCode { get; set; }
        [JsonProperty("jobTitleEn")]
        public string JobTitleEN { get; set; }
        [JsonProperty("jobTitleAr")]
        public string JobTitleAR { get; set; }
        [JsonProperty("employeeclassCode")]
        public string EmployeeclassCode { get; set; }
        [JsonProperty("employeeclassDescription")]
        public string EmployeeclassDesc { get; set; }
        [JsonProperty("payGradCode")]
        public string PayGradCode { get; set; }
        [JsonProperty("fet")]
        public string FTE { get; set; }
        [JsonProperty("toBeRecruited")]
        public bool ToBeRecruited { get; set; }
        [JsonProperty("sectorCode")]
        public string SectorCode { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEN { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAR { get; set; }
        [JsonProperty("sectorType")]
        public string SectorType { get; set; }
        [JsonProperty("generalDepartCode")]
        public string GeneralDepartmentCode { get; set; }
        [JsonProperty("generalDepartEn")]
        public string GeneralDepartmentEN { get; set; }
        [JsonProperty("generalDepartAr")]
        public string GeneralDepartmentAR { get; set; }
        [JsonProperty("generalDepartType")]
        public string GeneralDepartmentType { get; set; }
        [JsonProperty("departmentCode")]
        public string DepartmentCode { get; set; }
        [JsonProperty("departmentEn")]
        public string DepartmentEN { get; set; }
        [JsonProperty("departmentAr")]
        public string DepartmentAR { get; set; }
        [JsonProperty("departmentType")]
        public string DepartmentType { get; set; }
        [JsonProperty("devisionCode")]
        public string DevisionCode { get; set; }
        [JsonProperty("devisionEn")]
        public string DevisionEN { get; set; }
        [JsonProperty("devisionAr")]
        public string DevisionAR { get; set; }
        [JsonProperty("devisionType")]
        public string DevisionType { get; set; }
        [JsonProperty("sectionCode")]
        public string SectionCode { get; set; }
        [JsonProperty("sectionEn")]
        public string SectionEN { get; set; }
        [JsonProperty("sectionAr")]
        public string SectionAR { get; set; }
        [JsonProperty("sectionType")]
        public string SectionType { get; set; }
        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }
        [JsonProperty("unitEn")]
        public string UnitEN { get; set; }
        [JsonProperty("unitAr")]
        public string UnitAR { get; set; }
        [JsonProperty("unitType")]
        public string UnitType { get; set; }
        [JsonProperty("costcentre")]
        public string Costcentre { get; set; }
        [JsonProperty("multipleIncumbentAllowed")]
        public bool MultipleIncumbentAllowed { get; set; }
        [JsonProperty("budgetedPosition")]
        public bool BudgetedPosition { get; set; }
        [JsonProperty("positionCriticality")]
        public string PositionCriticality { get; set; }
        [JsonProperty("standardWeeklyHours")]
        public int StandardWeeklyHours { get; set; }
        [JsonProperty("criticalityScore")]
        public int CriticalityScore { get; set; }
        [JsonProperty("jobRequisition")]
        public string JobRequisition { get; set; }
        [JsonProperty("notes")]
        public string Notes { get; set; }
        [JsonProperty("hireLevelPosition")]
        public string Hirelevelposition { get; set; }
        [JsonProperty("minsalary")]
        public float? MinimumSalary { get; set; }
        [JsonProperty("maxsalary")]
        public float? MaximumSalary { get; set; }
        [JsonProperty("regularOrTemporary")]
        public int RegularOrTemporary { get; set; }
        [JsonProperty("comment")]
        public string Comment { get; set; }
        [JsonProperty("discription")]
        public string Discription { get; set; }
        [JsonProperty("hRBPCode")]
        public string HRBCode { get; set; }
        [JsonProperty("hRBPEmail")]
        public string HRBPEmail { get; set; }
        [JsonProperty("hRBPFullNameEn")]
        public string HRBFullNameEn { get; set; }
        [JsonProperty("hRBPFullNameAr")]
        public string HRBFullNameAr { get; set; }
        [JsonProperty("hiringMangerCode")]
        public string HiringMangerCode { get; set; }
        [JsonProperty("hiringMangerEmail")]
        public string HiringMangerEmail { get; set; }
        [JsonProperty("hiringMangerFullNameEn")]
        public string HiringMangerFullNameEn { get; set; }
        [JsonProperty("hiringMangerFullNameAr")]
        public string HiringMangerFullNameAr { get; set; }
        [JsonProperty("locationCode")]
        public string LocationCode { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAR { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEN { get; set; }
        [JsonProperty("jobStatusId")]
        public int? JobStatusId { get; set; }
        [JsonProperty("modifiedDate")]
        public DateTime? ModifiedDate { get; set; }
        [JsonProperty("modifiedByCode")]
        public string ModifiedById { get; set; }
        [JsonProperty("createdByCode")]
        public string CreateById { get; set; }
        [JsonProperty("securityClearanceRequired")]
        public string SecurityClearanceRequired { get; set; }
        [JsonProperty("empTypDescEn")]
        public string EmploymentTypDescriptionEn { get; set; }
        [JsonProperty("empTypDescAr")]
        public string EmploymentTypDescriptionAr { get; set; }
        [JsonProperty("jobTitleClassification")]
        public string JobTitleClassification { get; set; }
        [JsonProperty("dateOfRelease")]
        public DateTime? DateOfRelease_More { get; set; }
        [JsonProperty("jobFamily3")]
        public string JobFamily3_More { get; set; }
        [JsonProperty("fTE2")]
        public string FTE2_More { get; set; }
        [JsonProperty("remarkComment")]
        public string RemarkComment_More { get; set; }
        [JsonProperty("lastUpdate")]
        public DateTime? LastUpdate_More { get; set; }
    }
}
