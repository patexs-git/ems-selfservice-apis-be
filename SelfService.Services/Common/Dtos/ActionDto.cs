using System;

namespace SelfService.Services.Common.Dtos
{
    public class ActionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string ActionTakenLabel { get; set; }
        public string StyleCode { get; set; }
        public string ButtonStyleCode { get; set; }
        public string ActionCode { get; set; }
        public bool? IsCommentRequired { get; set; }
        public bool? IsFormValidateBeforeExecuteActionRequired { get; set; }
        public bool IsAttachmentRequired { get; set; }
    }
}
