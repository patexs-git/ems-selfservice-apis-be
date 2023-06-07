using System; 

namespace SelfService.Services.Services.TasksService.Dto
{
    public class GetAddtionalFormDataFromTaskDto
    {
        public Guid RequestId { get; set; }
        public string AddtionalFormCode { get; set; }  
        public string AdditionalDataEditableLevel { get; set; }  
    }
}
