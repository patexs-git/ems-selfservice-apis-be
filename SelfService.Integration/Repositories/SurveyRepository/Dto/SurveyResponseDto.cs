namespace SelfService.Integration.Repositories.SurveyRepository.Dto
{
    public class SurveyResponseDto
    {
        public Header header { get; set; }
        public string httpCode { get; set; }
        public string httpMessage { get; set; }
        public string moreInformation { get; set; }
    }

    public class Status
    {
        public string code { get; set; }
        public string description { get; set; }
    }

    public class Header
    {
        public string requestID { get; set; }
        public Status status { get; set; }
    }
}