using System;
using System.Net.Mail;
using Newtonsoft.Json;

namespace SelfService.Domain.DTOS.Service.StcItAccess
{
    public class StcItAccessDto
    {
        [JsonProperty("serviceType")]
        public Reason ServiceType { get; set; }

        [JsonProperty("reason")]
        public Reason Reason { get; set; }

        [JsonProperty("comments")]
        public string Comments { get; set; }

        [JsonProperty("attachments")]
        public Attachment[] Attachments { get; set; }

        [JsonProperty("acknowldege1")]
        public Acknowldege Acknowldege1 { get; set; }

        [JsonProperty("acknowldege2")]
        public Acknowldege Acknowldege2 { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("storeId")]
        public string StoreId { get; set; }

        [JsonProperty("accountDetails")]
        public AccountDetails AccountDetails { get; set; }

        [JsonProperty("empDetails")]
        public EmpDetails EmpDetails { get; set; }
    }
    public partial class AccountDetails
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }

        [JsonProperty("systemUserName")]
        public string SystemUserName { get; set; }

        [JsonProperty("systemUserStatus")]
        public object SystemUserStatus { get; set; }

        [JsonProperty("statusId")]
        public long StatusId { get; set; }
    }

    public partial class Acknowldege
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }

    public partial class Attachment
    {
        [JsonProperty("attachmentURL")]
        public Uri AttachmentUrl { get; set; }

        [JsonProperty("attachmentName")]
        public string AttachmentName { get; set; }

        [JsonProperty("attachmentExtension")]
        public string AttachmentExtension { get; set; }

        [JsonProperty("attachmentSize")]
        public double AttachmentSize { get; set; }

        [JsonProperty("attachmentType")]
        public string AttachmentType { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public partial class EmpDetails
    {
        [JsonProperty("businessGrpId")]
        public string BusinessGrpId { get; set; }

        [JsonProperty("personId")]
        public string PersonId { get; set; }

        [JsonProperty("empNumber")]
        public string EmpNumber { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }

        [JsonProperty("businessGrpName")]
        public string BusinessGrpName { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("costCenter")]
        public string CostCenter { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("supervisorId")]
        public string SupervisorId { get; set; }

        [JsonProperty("nationalIdentifier")]
        public string NationalIdentifier { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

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

        [JsonProperty("departmentCat")]
        public string DepartmentCat { get; set; }

        [JsonProperty("job")]
        public string Job { get; set; }

        [JsonProperty("nationality")]
        public string Nationality { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("probationEndDate")]
        public string ProbationEndDate { get; set; }

        [JsonProperty("storeName")]
        public string StoreName { get; set; }

        [JsonProperty("userStatus")]
        public string UserStatus { get; set; }

        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("personType")]
        public string PersonType { get; set; }
    }

    public partial class Reason
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }
}
