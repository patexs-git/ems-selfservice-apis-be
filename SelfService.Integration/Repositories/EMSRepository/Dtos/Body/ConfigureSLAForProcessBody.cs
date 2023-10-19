using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class ConfigureSLAForProcessBody
    {
        [JsonProperty("configureSLAForProcessRequest")]
        public ConfigureSLAForProcessRequest ConfigureSLAForProcessRequest { get; set; }
    }
    public class ConfigureSLAForProcessRequest
    {
        [JsonProperty("configType")]
        public string ConfigType { get; set; }
        [JsonProperty("body")]
        public body Body { get; set; }
    }
    public class body
    {
        [JsonProperty("modelID")]
        public string ModelID { get; set; }
        [JsonProperty("taskTypeID")]

        public string TaskTypeID {get;set;}
        [JsonProperty("stepLabel")]

        public string StepLabel {get;set;}
        [JsonProperty("stepID")]
        public string StepID {get;set;}
        [JsonProperty("SLAInHours")]
        public string SLAInHours {get;set;}
        [JsonProperty("SLAActions")]
        public string SLAActions {get;set;}
        [JsonProperty("SLAEscalationInHours")]
        public string SLAEscalationInHours {get;set;}
        [JsonProperty("SLAEscalationActions")]
        public string SLAEscalationActions {get;set;}
        [JsonProperty("taskTypeName")]
        public string TaskTypeName {get;set;}
        [JsonProperty("maxReminderCount")]
        public string MaxReminderCount {get;set;}
        [JsonProperty("maxEscalationCount")]
        public string MaxEscalationCount {get;set;}
        [JsonProperty("isEnabled")]
        public string IsEnabled {get;set;}
        [JsonProperty("businessService")]
        public string BusinessService {get;set;}
        [JsonProperty("businessServiceAr")]
        public string BusinessServiceAr {get;set; }
        [JsonProperty("formCode")]
        public string FormCode {get;set;}
        [JsonProperty("pendingOn")]
        public string PendingOn {get;set;}
        [JsonProperty("pendingOnAr")]
        public string PendingOnAr {get;set;}
        [JsonProperty("SLAEscalationFocalPoint")]
        public string SLAEscalationFocalPoint {get;set;}
        [JsonProperty("system")]
        public string System { get; set; }
    }
}
