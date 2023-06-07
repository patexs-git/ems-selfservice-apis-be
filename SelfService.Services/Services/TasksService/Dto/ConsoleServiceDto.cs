using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ConsoleServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<ConsoleRequestDto> ConsoleRequestDtos { get; set; }
        public List<ConsoleGroupDto> ConsoleGroupDtos { get; set; }
    }

    public class ConsoleRequestDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
    public class ConsoleGroupDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
