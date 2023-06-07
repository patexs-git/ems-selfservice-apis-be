using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.TemplateRepository.Dto
{
    public class TemplateResponseDto
    {
        public string message { get; set; }
        public bool success { get; set; }
        public string errorCode { get; set; }
        public string result { get; set; }
        public bool isActive { get; set; }
    }
}
