using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class ReleaseApprovalFormDto
    {
        public string releaseDescription { get; set; }
        public string impactedSystems { get; set; }
        public string impactDescription { get; set; }
        public string releaseStartDate { get; set; }
        public string releaseEndDate { get; set; }
        public double downtimeDuration { get; set; }
        public int releaseVersionNumber { get; set; }
        public List<DropDownDto> targetPorts { get; set; }
        public object portName { get; set; }
        public int numberOfTestCases { get; set; }
        public int? crNumber { get; set; }
        public string crqId { get; set; }
        public List<ReleaseItemsTable> releaseItemsTable { get; set; }
        public Attachments attachments { get; set; }
    }
    public class Attachments
    {
        public string name { get; set; }
        public string type { get; set; }
        public string label { get; set; }
        public List<AttachmentDto> value { get; set; }
    }
    public class ReleaseItemsTable
    {
        public int? crNumber_from_control { get; set; }
        public string crqId_from_control { get; set; }
    }
}
