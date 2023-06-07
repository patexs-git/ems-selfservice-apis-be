using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService.Dto
{
    public class TransferSpecialCircuLevelConfigCommonModel
    {
        [JsonProperty("jobTitel")]
        public TransferSpecialCircuLevelConfigCommonDetailsModel JobTitel { get; set; }
        [JsonProperty("sector")]
        public TransferSpecialCircuLevelConfigCommonDetailsModel Sector { get; set; }
        [JsonProperty("generalDepartment")]
        public TransferSpecialCircuLevelConfigCommonDetailsModel GeneralDepartment { get; set; }
        [JsonProperty("department")]
        public TransferSpecialCircuLevelConfigCommonDetailsModel Department { get; set; }
        [JsonProperty("division")]
        public TransferSpecialCircuLevelConfigCommonDetailsModel Division { get; set; }
        [JsonProperty("focalPoint")]
        public TransferSpecialCircuLevelConfigCommonDetailsModel FocalPoint { get; set; }
    }

    public class TransferSpecialCircuLevelConfigCommonDetailsModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("nameAr")]
        public string NameAr { get; set; }

        [JsonProperty("nameEn")]
        public string NameEn { get; set; }
    }
}
