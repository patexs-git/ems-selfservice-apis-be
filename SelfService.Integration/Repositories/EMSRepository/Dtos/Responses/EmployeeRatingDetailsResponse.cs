namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeRatingDetailsResponse
    {
        public status status { get; set; }
        public ratingDetails ratingDetails { get; set; }
    }
    public class status
    {
        public string statusCode { get; set; }
        public string message { get; set; }
    }
    public class ratingDetails
    {
        public string Rating { get; set; }
        public string Label { get; set; }
        public string EndDate { get; set; }
        public string StartDate { get; set; }
        public string LatestRating { get; set; }
        public string SecondLatestRating { get; set; }
    }
}