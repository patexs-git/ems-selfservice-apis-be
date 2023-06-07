using System;

namespace SelfService.Services.Services.RequestServices.Dto.Bpm
{
    public class BpmUpdateRequestDto
    {
        public string RequestId { get; set; }
        public string StatusCode { get; set; }
        public string PendingOn { get; set; }
        public string IsRequestCompleted { get; set; }
        public Guid? BpmProcessId { get; set; }
        public string IsEditable { get; set; }
        public string IsMobileEditable { get; set; }
        public string IsAssignUser { get; set; }
        public string ApproverLevelName { get; set; }
        public string IsAdditionalDataEditable { get; set; }
        public string IsAdditionalDataView { get; set; }
        public string IsWithdrawal { get; set; }
        public Guid? MessageId { get; set; } // will be used in logs
        public string ItRequestId { get; set; }
        public string IsReopenAllowed { get; set; }
        public bool IsPrintable { get; set; } = false;
        public string AdditionalDataEditableLevel { get; set; }

    }

  
}