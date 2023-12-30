using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Services.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class AssetTransferDto
    {
        public string employeeName { get; set; }
        public string employeeNumber { get; set; }
        public string businessUnit { get; set; }
        public string division { get; set; }
        public string department { get; set; }
        public string mobileNumber { get; set; }
        public string employeePhoneExt { get; set; }
        public DropDownDto location { get; set; }
        public DropDownDto subLocation { get; set; }
        public DropDownDto assetsDDL { get; set; }
        public string deviceName { get; set; }
        public string instanceID { get; set; }
        public string manufacturer { get; set; }
        public string modelNumber { get; set; }
        public string serialNumber { get; set; }
        public string description { get; set; }
        public string details { get; set; }
        public Attachments attachments { get; set; }
        public SelectedReceiver selectReceiverName { get; set; }
        public string employeeNameReceiver { get; set; }
        public string employeeNumberReceiver { get; set; }
        public string businessUnitReceiver { get; set; }
        public string divisionReceiver { get; set; }
        public string departmentReceiver { get; set; }
        public DropDownDto locationReceiver { get; set; }
        public DropDownDto subLocationReceiver { get; set; }
    }
    public class SelectedReceiver 
    {
        public string key { get; set; }
        public string text { get; set; }
        public string email { get; set; }
        public string employeeNumber { get; set; }
        public string businessUnit { get; set; }
        public string division { get; set; }
        public string department { get; set; }
        public string mobileNumber { get; set; }
    }
}
