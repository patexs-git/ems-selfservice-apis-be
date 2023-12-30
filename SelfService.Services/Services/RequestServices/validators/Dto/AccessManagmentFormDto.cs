using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using SelfService.Services.Services.RequestServices.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{    

    public class AccessManagmentFormDto
    {
        public string EmpName { get; set; }
        public string EmpPhone { get; set; }
        public string DirectManager { get; set; }
        public string EmpEmail { get; set; }
        public string BusinessUnit { get; set; }
        public string JobTitle { get; set; }
        public DropDownDto ApplicationType { get;   set; }
        public DropDownDto ApplicationName { get; set; }
        public Payload payload { get; set; }
        public Attachments attachments { get; set; }

    }
    public class Payload
    {
        public bool? confirmMessage { get; set; }
        public bool? policyDeclaration { get; set; }
        public string policyDeclarationVersion { get; set; }
    }

}
