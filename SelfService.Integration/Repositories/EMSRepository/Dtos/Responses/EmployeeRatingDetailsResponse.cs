using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeRatingDetailsResponse
    {
        [JsonProperty("ratingDetails")]
        public RatingDetails RatingDetails { get; set; }
    }
    public class RatingDetails
    {
        [JsonProperty("rating")]
        public string Rating { get; set; }
        [JsonProperty("label")]
        public string Label { get; set; }
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        [JsonProperty("latestRating")]
        public string LatestRating { get; set; }
        [JsonProperty("secondLatestRating")]
        public string SecondLatestRating { get; set; }
    }
}