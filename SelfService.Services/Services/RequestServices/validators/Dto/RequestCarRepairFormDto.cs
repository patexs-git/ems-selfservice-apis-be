using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using SelfService.Services.Services.RequestServices.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class RequestCarRepairFormDto
    {
        public string employeeName { get; set; }
        public string jobId { get; set; }
        public string department { get; set; }
        public string jobTitle { get; set; }
        public string location { get; set; }
        public DropDownDto subService { get; set; }
        public Attachments attachments { get; set; }
    }
}
