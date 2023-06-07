using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EMSResponse<T> where T : class
    {
        [JsonProperty("errors")]
        public List<Error> Errors { get; set; }
        [JsonProperty("response")]
        public T Response { get; set; }
    }
    //LookupRepository   LookupResponse
    public class Error
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("links")]
        public Links links { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("detail")]
        public string Detail { get; set; }
        [JsonProperty("source")]
        public Source Source { get; set; }
        [JsonProperty("meta")]
        public string Meta { get; set; }
    }

    public class Links
    {
        [JsonProperty("about")]
        public string About { get; set; }
    }


    public class Source
    {
        [JsonProperty("pointer")]
        public string Pointer { get; set; }
        [JsonProperty("parameter")]
        public string Parameter { get; set; }
    }

    public class Status
    {
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("statusCode")]
        public string StatusCode { get; set; }
    }
}
