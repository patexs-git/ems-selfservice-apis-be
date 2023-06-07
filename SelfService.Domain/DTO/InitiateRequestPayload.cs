namespace SelfService.Domain.DTO
{
    public class InitiateRequestPayload
    {
        public InitiateRequestDto[] Payload { get; set; }
        public string Comment { get; set; }
        public bool IsPrivate { get; set; }
        public string AddtionalFormCode { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
    }



}
