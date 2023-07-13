using Newtonsoft.Json;
using SelfService.Entities.Enum;
using System;

namespace SelfService.Services.Services.AdminDashboard.Dto
{
    public class GovExcelExportDto
    {

        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }

        [JsonProperty("arStatus")]
        public string StatusAr { get; set; }
        [JsonProperty("enStatus")]
        public string StatusEn { get; set; }
   
        [JsonProperty("pendingOnAr")]
        public string PendingOnAr { get; set; }
        [JsonProperty("pendingOnEn")]
        public string PendingOnEn { get; set; }

        //[JsonProperty("pendingOnUser")]
        //public string PendingOnUser { get; set; }
        [JsonProperty("jobTitle")]
        public string JobTitle { get; set; }
        [JsonProperty("requesterName")]
        public string EmployeeName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("gender")]
        public string  Gender { get; set; }
        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }
        [JsonProperty("livingWithFamily")]
        public string LivingWithFamily { get; set; }
        [JsonProperty("empCat")]
        public string EmployeeCategory { get; set; }
        [JsonProperty("jobNumber")]
        public string JobNumber { get; set; }
        [JsonProperty("residenceNumber")]
        public string ResidenceNumber { get; set; }
        [JsonProperty("contractType")]
        public string ContractType { get; set; }

        [JsonProperty("jobDegree")]
        public string JobDegree { get; set; }

        [JsonProperty("startDate")]//hiring date
        public string StartDate { get; set; }

        [JsonProperty("newSectorKey")] //1
        public string NewSectorKey { get; set; }
        [JsonProperty("newSectorName")]
        public string NewSectorName { get; set; }

        [JsonProperty("newGenDeptKey")] //2
        public string NewGeneralDepartmentKey { get; set; }
        [JsonProperty("newGenDeptName")]
        public string NewGeneralDepartmentName { get; set; }

        [JsonProperty("newDeptKey")] //3
        public string NewDepartmentKey { get; set; }
        [JsonProperty("newDeptName")]
        public string NewDepartmentName { get; set; }
        [JsonProperty("newDivKey")] //4
        public string NewDivisionKey { get; set; }
        [JsonProperty("newDivName")]
        public string NewDivisionName { get; set; }

        [JsonProperty("newSectionKey")] //5
        public string NewSectionKey { get; set; }
        [JsonProperty("newSectionName")]
        public string NewSectionName { get; set; }

        [JsonProperty("newUnitKey")] //6
        public string NewUnitKey { get; set; }
        [JsonProperty("newUnitName")]
        public string NewUnitName { get; set; }


        [JsonProperty("curLocKey")]
        public string CurrentLocationKey { get; set; }
        [JsonProperty("curLocName")]
        public string CurrentLocationName { get; set; }
        [JsonProperty("newLocKey")]
        public string NewLocationKey { get; set; }
        [JsonProperty("newLocName")]
        public string NewLocationName { get; set; }

        [JsonProperty("createdDate")]
        public DateTime? CreatedDate { get; set; }
        [JsonProperty("modifiedByDate")]
        public DateTime? ModifiedByDate { get; set; }
        [JsonProperty("spCaseTypeName")]
        public string SpecialCaseTypeName { get; set; }
        [JsonProperty("spCaseCatName")]
        public string SpecialCaseCategoryName { get; set; }
        [JsonProperty("caseDesc")]
        public string CaseDescription { get; set; }
        [JsonProperty("note")]
        public string Notes { get; set; }

        //1
        [JsonProperty("actionMobilityAr")]
        public string ActionMobilityAr { get; set; }
        [JsonProperty("actionMobilityEn")]
        public string ActionMobilityEn { get; set; }
        [JsonProperty("actionMobilityNote")]
        public string ActionMobilityNote { get; set; }
        [JsonProperty("actionMobilityDate")]
        public DateTime? ActionMobilityDate { get; set; }


        //2
        [JsonProperty("actionMedicalAr")]
        public string ActionMedicalAr { get; set; }
        [JsonProperty("actionMedicalEn")]
        public string ActionMedicalEn { get; set; }
        [JsonProperty("actionMedicalNote")]
        public string ActionMedicalNote { get; set; }
        [JsonProperty("medicalRecommendation")]
        public string MedicalRecommendation { get; set; }
        [JsonProperty("actionMedicalDate")]
        public DateTime? ActionMedicalDate { get; set; }


        //3
        [JsonProperty("actionSpecialCircumstancesAr")] // SPECIAL COMMITE
        public string ActionSpecialCircumstancesAr { get; set; }
        [JsonProperty("actionSpecialCircumstancesEn")]
        public string ActionSpecialCircumstancesEn { get; set; }
        [JsonProperty("actionSpecialCircumstancesNote")]
        public string ActionSpecialCircumstancesNote { get; set; }
        [JsonProperty("actionSpecialCircumstancesDate")]
        public DateTime? ActionSpecialCircumstancesDate { get; set; }

        //4

        [JsonProperty("actionHRBusinessPartnerAr")]
        public string ActionHRBusinessPartnerAr { get; set; }
        [JsonProperty("actionHRBusinessPartnerEn")]
        public string ActionHRBusinessPartnerEn { get; set; }
        [JsonProperty("actionHRBusinessPartnerNote")]
        public string ActionHRBusinessPartnerNote { get; set; }

        [JsonProperty("actionHRBusinessPartnerDataEnter")]
        public string ActionHRBusinessPartnerDataEnter { get; set; }
        [JsonProperty("actionHRBusinessPartnerDate")]
        public DateTime? ActionHRBusinessPartnerDate { get; set; }

        //5

        [JsonProperty("actionCompensationAr")]
        public string ActionCompensationAr { get; set; }
        [JsonProperty("actioncompensationEn")]
        public string ActionCompensationEn { get; set; }
        [JsonProperty("actioncompensationNote")]
        public string ActionCompensationNote { get; set; }
        [JsonProperty("actioncompensationDate")]
        public DateTime? ActionCompensationDate { get; set; }

        //6
        [JsonProperty("actionPayrollAr")]
        public string ActionPayrollAr { get; set; }
        [JsonProperty("actionPayrollEn")]
        public string ActionPayrollEn { get; set; }
        [JsonProperty("actionPayrollNote")]
        public string ActionPayrollNote { get; set; }
        [JsonProperty("actionPayrollDate")]
        public DateTime? ActionPayrollDate { get; set; }

        //7
        [JsonProperty("actionMobilityDirectorAr")]
        public string ActionMobilityDirectorAr { get; set; }
        [JsonProperty("actionMobilityDirectorEn")]
        public string ActionMobilityDirectorEn { get; set; }
        [JsonProperty("actionMobilityDirectorNote")]
        public string ActionMobilityDirectorNote { get; set; }
        [JsonProperty("actionMobilityDirectorDate")]
        public DateTime? ActionMobilityDirectorDate { get; set; }

        //8
        [JsonProperty("actionGMTalentManagementAr")]
        public string ActionGMTalentManagementAr { get; set; }
        [JsonProperty("actionGMTalentManagementEn")]
        public string ActionGMTalentManagementEn { get; set; }
        [JsonProperty("actionGMTalentManagementNote")]
        public string ActionGMTalentManagementNote { get; set; }
        [JsonProperty("actionGMTalentManagementDate")]
        public DateTime? ActionGMTalentManagementDate { get; set; }

        //9
        [JsonProperty("actionDeputyGovernorHRAr")]
        public string ActionDeputyGovernorHRAr { get; set; }
        [JsonProperty("actionDeputyGovernorHREn")]
        public string ActionDeputyGovernorHREn { get; set; }
        [JsonProperty("actionDeputyGovernorHRNote")]
        public string ActionDeputyGovernorHRNote { get; set; }
        [JsonProperty("actionDeputyGovernorHRDate")]
        public DateTime? ActionDeputyGovernorHRDate { get; set; }

        //10
        [JsonProperty("actionGavernerAr")]
        public string ActionGavernerAr { get; set; }
        [JsonProperty("actionGavernerEn")]
        public string ActionGavernerEn { get; set; }
        [JsonProperty("actionGavernerNote")]
        public string ActionGavernerNote { get; set; }
        [JsonProperty("actionGavernerDate")]
        public DateTime? ActionGavernerDate { get; set; }
        public string Score { get; set; }

    }
}
