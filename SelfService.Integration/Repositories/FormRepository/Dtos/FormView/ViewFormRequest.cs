using System.Collections.Generic;

namespace SelfService.Integration.Repositories.FormRepository.Dtos.FormView
{
    public class ViewFormRequest
    {
        public string FormCode { get; set; }
        public int? Version { get; set; }
        public List<ViewValue> Values { get; set; }
    }


    public class ViewValue
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public List<object> Value { get; set; }
    }
    public class TaskSubmittedRowDataJsonDto
    {
        public List<ViewValue> Payload { get; set; }
        public string Comment { get; set; }
        public string IsPrivate { get; set; }
        public string AddtionalFormCode { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
    }
    public class AdditionalJsonDto
    {
        public List<ViewValue> Value { get; set; }
        public string SubmitUser { get; set; }
        public string MultipleValue { get; set; }
        public string Label { get; set; }
        public string Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
    }
}
