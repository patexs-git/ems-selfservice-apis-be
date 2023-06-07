using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto
{
    public class GetFilterAppsInCurrentManagerResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("codePosition")]
        public string Position { get; set; }
        //[JsonProperty("code")]
        //public string Code { get; set; }
        //[JsonProperty("position")]
        //public string Position { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("empIdEmpName")]
        public string Employee { get; set; }

        [JsonProperty("managerName")]
        public string ManagerName { get; set; }

        // for filter drop down list to be able to use as base model  
        #region filter
        //[JsonProperty("nameAr")]
        //public string ManagerNameAr { get; set; }

        //[JsonProperty("nameEn")]
        //public string ManagerNameEn { get; set; }

        //[JsonProperty("id")]
        //public string ManagerEmail { get; set; }

        // separated in evere cards it is depend on condition 
        //[JsonProperty("nameAr")]
        //public string EmployeeNameAr { get; set; }

        //[JsonProperty("nameEn")]
        //public string EmployeeNameEn { get; set; }

        //[JsonProperty("id")]
        //public string EmployeeNameId { get; set; }
        #endregion

        [JsonProperty("currentLevel1")]
        public string CurrentSectorDeputyShip { get; set; }

        [JsonProperty("currentLevel2")]
        public string CurrentGeneralDepartment { get; set; }

        [JsonProperty("currentLocation")]
        public string CurrentLocation { get; set; }

        [JsonProperty("dateOfApplication")]
        public string DateOfApplication { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }
}
