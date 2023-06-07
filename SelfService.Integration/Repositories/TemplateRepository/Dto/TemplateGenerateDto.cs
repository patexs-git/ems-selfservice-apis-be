using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.TemplateRepository.Dto
{
    public class TemplateGenerateDto
    {
        public string TemplateCode { get; set; }
        public Dictionary<string, dynamic> Parameters { get; set; }
    }

    public class htmlDto
    {
        public string Html { get; set; }
    }
}
