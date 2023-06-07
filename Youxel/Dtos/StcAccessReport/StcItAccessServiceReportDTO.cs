using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Youxel.Dtos.StcAccessReport
{
    public class StcItAccessServiceReportDTO
    {
        public Guid Id { get; set; }
        public string RequestId { get; set; }
        public string PendingOn { get; set; }
        public string CreatedByEmail { get; set; }
        public string CreatedByEmployeeNumber { get; set; }
        public string MobileNumber { get; set; }
        public string RequestDate { get; set; }
        public string Status { get; set; }
        public string SubmittedData { get; set; }
        // from meta data
        public string scuServiceId { get; set; }
        public string StcReferenceNumber { get; set; }
        public string StcSystemName { get; set; }
        // from submitted row
        public List<SerializedSubmittedRowDataJson> SerializedSubmittedRowDataJson { get; set; }
    }
}



public class ServiceType
{

    [JsonProperty("key")]
    public int Key { get; set; }

    [JsonProperty("label")]
    public string Label { get; set; }

}

public class ServiceProvide
{

    [JsonProperty("key")]
    public int Key { get; set; }

    [JsonProperty("label")]
    public string Label { get; set; }

}

public class Reason
{

    [JsonProperty("key")]
    public int Key { get; set; }

    [JsonProperty("label")]
    public string Label { get; set; }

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

public class EmpDetails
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
    public object ProbationEndDate { get; set; }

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
    public Arabic Arabic { get; set; } = new Arabic();

    [JsonProperty("religion")]
    public string Religion { get; set; }

    [JsonProperty("isErpUser")]
    public bool IsErpUser { get; set; }
}

public class DivisonData
{

    [JsonProperty("division")]
    public string Division { get; set; }

    [JsonProperty("subDivision")]
    public string SubDivision { get; set; }

}

public class ResValue
{

    [JsonProperty("serviceType")]
    public ServiceType ServiceType { get; set; } = new ServiceType();

    [JsonProperty("serviceProvide")]
    public ServiceProvide ServiceProvide { get; set; } = new ServiceProvide();

    [JsonProperty("reason")]
    public Reason Reason { get; set; } = new Reason();

    [JsonProperty("comments")]
    public string Comments { get; set; }

    [JsonProperty("storeId")]
    public string StoreId { get; set; }

    [JsonProperty("empDetails")]
    public EmpDetails EmpDetails { get; set; } = new EmpDetails();

    [JsonProperty("divisonData")]
    public DivisonData DivisonData { get; set; } = new DivisonData();

}

public class SerializedSubmittedRowDataJson
{

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("value")]
    public List<ResValue> Value { get; set; } = new List<ResValue>();

    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("label")]
    public string Label { get; set; }

}

