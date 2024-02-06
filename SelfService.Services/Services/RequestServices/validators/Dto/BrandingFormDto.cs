using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using SelfService.Services.Services.RequestServices.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{    

    public class BrandingFormDto
    {
        public DropDownDto serviceType { get; set; }
        public DropDownDto fileType { get; set; }
        public DropDownDto fileTypeName { get; set; }
        public string requestDetails { get; set; }
        public Attachments attachments { get; set; }
    }

}
