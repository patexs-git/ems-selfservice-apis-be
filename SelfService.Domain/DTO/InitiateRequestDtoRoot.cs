using Newtonsoft.Json.Linq;
using SelfService.Entities.Enum;
using System.Collections.Generic;

namespace SelfService.Domain.DTO
{
    public class InitiateRequestDtoRoot
    {
        //Use in Case Resubmit request 
        public string RequestId { get; set; }
        public string TaskId { get; set; }
        public InitiateRequestDto[] Payload { get; set; }

        public string FormCode { get; set; }

        public int FormVersion { get; set; }

        //public string AdditionalFormCode { get; set; }

        //public int? AdditionalFormVersion { get; set; }

        public bool? OnBehalf { get; set; }
        //Sent request on behalf with selected user details as a creator
        public bool? OnBehalfReplace { get; set; }
        public bool? UpdateBpm { get; set; }

        public string CreatedForUsername { get; set; }
        public string? isWithdrawal { get; set; } = "FALSE";

        public List<string> ControllersNamesAr { get; set; }
        public List<string> ControllersNamesEn { get; set; }
        public OnBehalfType? OnBehalfType { get; set; }

        public Dictionary<string,string> AdditionalInfo { get; set; }

    }
}