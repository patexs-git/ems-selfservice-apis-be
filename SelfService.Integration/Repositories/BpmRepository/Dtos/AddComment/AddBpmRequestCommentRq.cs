using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment
{
    public class AddBpmRequestCommentRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }

        [JsonProperty("body")]
        public AddBpmRequestCommentBody Body { get; set; }
    }
}
