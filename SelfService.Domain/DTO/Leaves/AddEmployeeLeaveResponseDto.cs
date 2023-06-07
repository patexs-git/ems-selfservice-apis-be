namespace SelfService.Domain.DTO.Leaves
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class Status
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class ProviderErrorDetails
    {
        public string Message { get; set; }
        public string Status { get; set; }
        public string Key { get; set; }
    }

    public class MoreInformation
    {
        public string ProviderErrorMessage { get; set; }
        public ProviderErrorDetails ProviderErrorDetails { get; set; }
        public object Errors { get; set; }
    }

    public class Header
    {
        public string RequestID { get; set; }
        public Status Status { get; set; }
        public MoreInformation MoreInformation { get; set; }
    }
    
    public class AddEmployeeLeaveResponseDto
    {
        public Header Header { get; set; }
        public Result Result { get; set; }
    }

    public class Result
    {
        public string ExternalCode { get; set; }
    }



}