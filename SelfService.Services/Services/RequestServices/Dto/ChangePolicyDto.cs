using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class DDLDto
    {
        public string key { get; set; }
        public string text { get; set; }
    }

    public class AttachedDto
    {
        public string fileName { get; set; }
        public string size { get; set; }
        public string url { get; set; }
        public string extension { get; set; }
        public string fileId { get; set; }
        public string fileUrl { get; set; }
        public bool isSuccess { get; set; }
        public bool isPublic { get; set; }
        public object additionalProperty01 { get; set; }
        public object additionalProperty02 { get; set; }
        public object additionalProperty03 { get; set; }
        public object additionalProperty04 { get; set; }
        public string attachmentDisplaySize { get; set; }
    }

    public class Value
    {
        public DDLDto requestType { get; set; }
        public string policyName { get; set; }
        public DDLDto selectedPolicy { get; set; }
        public string attachedInfo { get; set; }
        public List<AttachedDto> previousAttached { get; set; }
        public List<AttachedDto> updatedAttached { get; set; }
        public List<AttachedDto> newAttached { get; set; }
        public string versionNumber { get; set; }
        public string approvalDate { get; set; }
        public string details { get; set; }
    }

    public class ChangePolicyDetailsDto
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<Value> value { get; set; }
        public string type { get; set; }
        public string label { get; set; }
        public string multipleValue { get; set; }
    }

    public class ChangeHRPolicyValuesDto : List<ChangePolicyDetailsDto>
    {

    }


    public class ChangeHRPolicyRequestsPortalListDto
    {
        public string PolicyKey { get; set; }
        public List<ChangeHRPolicyRequestsDto> Requests { get; set; }
    }

    public class ChangeHRPolicyRequestsDto
    {
        public Guid Id { get; set; }
        public string RequestId { get; set; }
        public string PolicySection { get; set; }
        [JsonIgnore]
        public string PolicyKey { get; set; }
        public string ApprovalDate { get; set; }
        public string VersionNumber { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePosition { get; set; }
        public string EmployeePhoto { get; set; }
        public DateTime? CreatedDate { get; set; }

    }



}
