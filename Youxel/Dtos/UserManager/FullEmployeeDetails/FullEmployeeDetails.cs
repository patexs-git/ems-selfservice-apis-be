using Newtonsoft.Json;

namespace Youxel.Dtos.UserManager.FullEmployeeDetails
{
    public class FullEmployeeDetails
    {

        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }

        [JsonProperty("businessGrouppId")]
        public string BusinessGrouppId { get; set; }

        [JsonProperty("personId")]
        public string PersonId { get; set; }

        [JsonProperty("assigmentId")]
        public string AssigmentId { get; set; }

        [JsonProperty("employeeNumber")]
        public string EmployeeNumber { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }

        [JsonProperty("businessGroupName")]
        public string BusinessGroupName { get; set; }

        [JsonProperty("positionType")]
        public string PositionType { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("costCenter")]
        public string CostCenter { get; set; }

        [JsonProperty("subDepartment")]
        public string SubDepartment { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("fax")]
        public string Fax { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("supervisor")]
        public string Supervisor { get; set; }

        [JsonProperty("supervisorId")]
        public string SupervisorId { get; set; }

        [JsonProperty("vacationRuleBeginDate")]
        public string VacationRuleBeginDate { get; set; }

        [JsonProperty("vacationRuleEndDate")]
        public string VacationRuleEndDate { get; set; }

        [JsonProperty("replaceBy")]
        public string ReplaceBy { get; set; }

        [JsonProperty("replaceByEmployeeNumber")]
        public string ReplaceByEmployeeNumber { get; set; }

        [JsonProperty("hod")]
        public string Hod { get; set; }

        [JsonProperty("nationalIdentifier")]
        public string NationalIdentifier { get; set; }

        [JsonProperty("organization")]
        public string Organization { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("storeCode")]
        public string StoreCode { get; set; }

        [JsonProperty("sector")]
        public string Sector { get; set; }

        [JsonProperty("division")]
        public string Division { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("section")]
        public string Section { get; set; }

        [JsonProperty("arabicName")]
        public string ArabicName { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("oldEmailAddress")]
        public string OldEmailAddress { get; set; }

        [JsonProperty("grade")]
        public string Grade { get; set; }

        [JsonProperty("hireDate")]
        public string HireDate { get; set; }

        [JsonProperty("lineManagerNumber")]
        public string LineManagerNumber { get; set; }

        [JsonProperty("lineManagerEmail")]
        public string LineManagerEmail { get; set; }

        [JsonProperty("lineManagerGrade")]
        public string LineManagerGrade { get; set; }

        [JsonProperty("lineManagerName")]
        public string LineManagerName { get; set; }

        [JsonProperty("lineManagerArabicName")]
        public string LineManagerArabicName { get; set; }

        [JsonProperty("lineManagerPosition")]
        public string LineManagerPosition { get; set; }

        [JsonProperty("actualLineManagerNumber")]
        public string ActualLineManagerNumber { get; set; }

        [JsonProperty("actualLineManagerGrade")]
        public string ActualLineManagerGrade { get; set; }

        [JsonProperty("managerNumber")]
        public string ManagerNumber { get; set; }

        [JsonProperty("departmentCat")]
        public string DepartmentCat { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("job")]
        public string Job { get; set; }

        [JsonProperty("nationality")]
        public string Nationality { get; set; }

        [JsonProperty("probationEndDate")]
        public string ProbationEndDate { get; set; }

        [JsonProperty("storeName")]
        public string StoreName { get; set; }

        [JsonProperty("userStatus")]
        public string UserStatus { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("arabic")]
        public Arabic Arabic { get; set; }

        [JsonProperty("religion")]
        public string Religion { get; set; }
      
        public bool IsErpUser { get; set; } = true;
    }

    public class Arabic
    {
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("nationality")]
        public string Nationality { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("sector")]
        public string Sector { get; set; }

        [JsonProperty("division")]
        public string Division { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("section")]
        public string Section { get; set; }

        [JsonProperty("lineManagerPosition")]
        public string LineManagerPosition { get; set; }

        [JsonProperty("relation")]
        public string Relation { get; set; }

        [JsonProperty("level")]
        public string Level { get; set; }
    }
}
