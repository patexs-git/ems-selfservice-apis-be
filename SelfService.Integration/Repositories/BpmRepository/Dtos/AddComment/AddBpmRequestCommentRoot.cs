using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment
{
    public class AddBpmRequestCommentRoot
    {
        [JsonProperty("addCommentRq")]
        public AddBpmRequestCommentRq AddCommentRq { get; set; }
    }
}
