using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Services.Services.RequestServices.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{

    public class DataCenterAccessFormDto
    {
        public DropDownDto accessTypeRequested { get; set; }
        public DropDownDto dataCenterLocation { get; set; }
        public DropDownDto accessFor { get; set; }
        public string date { get; set; }
        public string timeFrom { get; set; }
        public string timeTo { get; set; }
        public string purposeofAcces { get; set; }
        public string deviceInformation { get; set; }
        public string equipmentType { get; set; }
        public string others { get; set; }
        public string rackno { get; set; }
        public string requesterinformation { get; set; }
        public string employeeName { get; set; }
        public string employeeNumber { get; set; }
        public string businessunit { get; set; }
        public string division { get; set; }
        public string mobileNumber { get; set; }
        public string department { get; set; }
        public string visitorinformation { get; set; }
        public DropDownDto anyVisitors { get; set; }
        public string entityname { get; set; }
        public string VisitorContactName { get; set; }
        public string VisitorContactPhone { get; set; }
        public string IDNumber { get; set; }
        public string undefined { get; set; }
        public List<ItemTable> itemsTable { get; set; }
        public string validation_key_control { get; set; }
        public string Detaisl2 { get; set; }
        public string Service { get; set; }
        public List<AttachmentDto> Attachments { get; set; }

    }
    public class ItemTable
    {
        public string division_from_control { get; set; }
        public string department_control { get; set; }
        public string mobileNumber_control { get; set; }
        public string email_control { get; set; }
    }

}
