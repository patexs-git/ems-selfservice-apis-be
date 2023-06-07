using System.Collections.Generic;
using Newtonsoft.Json;
using SelfService.Integration.Repositories.FileRepository.Dtos;


namespace SelfService.Integration.Repositories.BpmRepository.Dtos.AddComment
{
    public class IsWithListForPrivateComments
    {
        [JsonProperty("isWhiteListed")]
        public string IsWhiteListed { get; set; }
       
    }
}
