using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Console
{
    public class ConsoleServiceDto
    {
        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public List<ConsoleRequestDto> ConsoleRequests { get; set; } = new List<ConsoleRequestDto>();
        public List<ConsoleGroupDto> ConsoleGroups { get; set; } = new List<ConsoleGroupDto>();
    }
}
