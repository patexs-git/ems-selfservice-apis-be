using Newtonsoft.Json;
using RestSharp.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class EMSSendTenureEndingMobilityTeamNotification 
    {
        [JsonProperty("sendNotificationNewRq")]
        public SendNotificationNewRq sendNotificationNewRq { get; set; }
    }
    public class SendNotificationNewRq
    {
        [JsonProperty("parameters")]
        public Parameter Parameter { get; set; }
    }
    public class Parameter
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("EMPLOYEE_NAME_AR")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("EMPLOYEE_NAME_EN")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("JOB_ID")]
        public string JobCode { get; set; }
        [JsonProperty("jobNameAr")]
        public string JobTitleAr { get; set; }
        [JsonProperty("jobNameEn")]
        public string JobTitleEn { get; set; }
        [JsonProperty("tenureEndDate")]
        public DateTime? TenureEndDate { get; set; }
    }
    #region Old Aggrement
    //public class EMSNotExtendRotationBody
    //{
    //    [JsonProperty("sendNotificationNewRq")]
    //    public SendNotificationNewRq sendNotificationNewRq { get; set; }

    //}
    //public class SendNotificationNewRq
    //{
    //    [JsonProperty("parameters")]
    //    public Parameters parameters { get; set; }
    //    [JsonProperty("templateCode")]
    //    public string TemplateCode { get; set; }
    //    [JsonProperty("subject")]
    //    public string Subject { get; set; }
    //    [JsonProperty("emailLists")]
    //    public List<string> emailLists { get; set; }
    //    [JsonProperty("attachments")]
    //    public List<Attachments> attachments { get; set; }
    //}
    //public class Parameters
    //{
    //    [JsonProperty("employeeId")]
    //    public string EmployeeId { get; set; }
    //    [JsonProperty("EMPLOYEE_NAME_AR")]
    //    public string EMPLOYEE_NAME_AR { get; set; }
    //    [JsonProperty("EMPLOYEE_NAME_EN")]
    //    public string EMPLOYEE_NAME_EN { get; set; }
    //    [JsonProperty("JOB_ID")]
    //    public string JOB_ID { get; set; }
    //    [JsonProperty("jobNameAr")]
    //    public string JobNameAr { get; set; }
    //    [JsonProperty("jobNameEn")]
    //    public string JobNameEn { get; set; }
    //    [JsonProperty("tenureEndDate")]
    //    public string TenureEndDate { get; set; }
    //}
    //public class Attachments
    //{
    //    [JsonProperty("fileContent")]
    //    public string FileContent { get; set; }
    //   [JsonProperty("fileName")]
    //    public string FileName { get; set; }
    //}
    #endregion
}
