using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Console
{
    public class ConsoleRequestDto
    {
        public string Code { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public Guid ConsoleServiceId { get; set; }
    }
}
