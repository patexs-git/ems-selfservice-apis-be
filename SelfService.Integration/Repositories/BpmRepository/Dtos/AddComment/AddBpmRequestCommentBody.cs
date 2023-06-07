using System.Collections.Generic;
using Newtonsoft.Json;
using SelfService.Integration.Repositories.FileRepository.Dtos;


namespace SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment
{
    public class AddBpmRequestCommentBody
    {
        [JsonProperty("itRequestId")]
        public string ItRequestId { get; set; }
        [JsonProperty("userName")]
        public string Username { get; set; }
        [JsonProperty("comment")]
        public string Comment { get; set; }
        //[JsonProperty("newRemedy")]
        //public bool? NewRemedy { get; set; }
        [JsonProperty("attachments")]
        public List<Base64ResponseDto> Attachments { get; set; }
    }
}
