using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using SelfService.Entities.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Domain.DTO.Leaves
{
    public class AddEmployeeLeaveSapRequestDto
    {
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string leaveType { get; set; }
        [SwaggerSchema("this property will set in BE")]
        public string approvalStatus { get; set; }
        [SwaggerSchema("this property will set in BE")]
        public LeaveRequestAttachment attachment { get; set; }
        public string replacementUser { get; set; }
        public string compassionateRelation { get; set; }
        public string accompanyingRelation { get; set; }
        public string businessPermissionPurpose { get; set; }
        public string examDate { get; set; }
    }
    public class AddEmployeeSickLeaveRequestDto
    {
        public string startDate { get; set; }
        public string endDate { get; set; }
        public LeaveRequestAttachment attachment { get; set; }
    }

    public class UpdateEmployeeLeaveSapRequestDto
    {
        public string externalCode { get; set; }
        public string leaveType { get; set; }
        public string approvalStatus { get; set; }
    }
    public class EmployeeLeaveRequestDto
    {
        [SwaggerSchema("this property will set by BE code")]
        [JsonProperty("actionType")]
        public string ActionType { get; set; }
        [JsonProperty("externalCode")]
        public string ExternalCode { get; set; }

        [JsonProperty("delegationId")]
        public string DelegationId { get; set; }

        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        [JsonProperty("leaveType")]
        public GeneralValue LeaveType { get; set; }
        [JsonProperty("replacementUser")]
        public UserValue ReplacementUser { get; set; }
        [JsonProperty("compassionateRelation")]
        public GeneralValue CompassionateRelation { get; set; }
        [JsonProperty("accompanyingRelation")]
        public GeneralValue AccompanyingRelation { get; set; }
        [JsonProperty("businessPermissionPurpose")]
        public GeneralValue BusinessPermissionPurpose { get; set; }
        public string AttachmentId { get; set; }
        [SwaggerSchema("this property will set by BE code")]
        [JsonProperty("attachmentName")]
        public string AttachmentName { get; set; }
        [JsonProperty("attachments")]
        public LeaveAttachmentControl Attachments { get; set; }
        [JsonProperty("attachmentUrl")]
        public string AttachmentUrl { get; set; }
        [JsonProperty("isFileManager")]
        public bool IsFileManager { get; set; }
        [JsonProperty("requestingDays")]
        public int? RequestingDays { get; set; }
        [JsonProperty("requestingHours")]
        public string RequestingHours { get; set; }
        [JsonProperty("examDate")]
        public string ExamDate { get; set; }
        [JsonProperty("commentUnexceptional")]
        public string commentUnexceptional { get; set; }
        [JsonProperty("leaveStatus")]
        public string? leaveStatus { get; set; }
    }

    public class LeaveAttachmentControl
    {
        [JsonProperty("value")]
        public List<LeaveAttachmentDto> Value { get; set; }
    }

    public class LeaveAttachmentDto
    {
        [JsonProperty("fileId")]
        public Guid FileId { get; set; }
        [JsonProperty("fileName")]
        public string FileName { get; set; }
        [JsonProperty("extension")]
        public string Extension { get; set; }
        [JsonProperty("size")]
        public string Size { get; set; }
        [JsonProperty("isPublic")]
        public bool IsPublic { get; set; }
        [JsonProperty("attachmentDisplaySize")]
        public string AttachmentDisplaySize { get; set; }
    }



    public class GeneralValue
    {
        [JsonProperty("key")]
        public string Key { get; set; } 
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

    public class UserValue
    {
        [JsonProperty("key")]
        public string Key { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }


    public class LeaveRequestAttachment
    {
        public string name { get; set; }
        public string content { get; set; }
    }

    public class ContinueEducationCheckRequestDto
    {
        public string employeeId { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
    }
}