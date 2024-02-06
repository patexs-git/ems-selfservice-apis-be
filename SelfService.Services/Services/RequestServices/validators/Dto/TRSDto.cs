using SelfService.Domain.DTO;
using SelfService.Services.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class TRSDto
    {
        public List<string> department { get; set; }
        public List<string> Reason { get; set; }
        public List<string> Details { get; set; }
        public List<AttachmentDto> Attachments { get; set; }
    }
}
