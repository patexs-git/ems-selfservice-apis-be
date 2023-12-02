using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class EMSNotExtendRotationBody
    {
        [JsonProperty("sendNotificationNewRq")]
        public SendNotificationNewRq sendNotificationNewRq { get; set; }

    }
    public class SendNotificationNewRq
    {
        [JsonProperty("parameters")]
        public Parameters parameters { get; set; }
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
        [JsonProperty("subject")]
        public string Subject { get; set; }
        [JsonProperty("emailLists")]
        public List<string> emailLists { get; set; }
        [JsonProperty("attachments")]
        public List<Attachments> attachments { get; set; }
    }
    public class Parameters
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("EMPLOYEE_NAME_AR")]
        public string EMPLOYEE_NAME_AR { get; set; }
        [JsonProperty("EMPLOYEE_NAME_EN")]
        public string EMPLOYEE_NAME_EN { get; set; }
        [JsonProperty("JOB_ID")]
        public string JOB_ID { get; set; }
        [JsonProperty("jobNameAr")]
        public string JobNameAr { get; set; }
        [JsonProperty("jobNameEn")]
        public string JobNameEn { get; set; }
        [JsonProperty("tenureEndDate")]
        public string TenureEndDate { get; set; }
    }
    public class Attachments
    {
        [JsonProperty("fileContent")]
        public string FileContent { get; set; }
       [JsonProperty("fileName")]
        public string FileName { get; set; }
    }
}
