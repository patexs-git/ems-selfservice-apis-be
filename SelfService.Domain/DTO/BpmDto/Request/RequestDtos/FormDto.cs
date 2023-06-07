using System.Collections.Generic;

namespace SelfService.Domain.DTO.BpmDto.Request.RequestDtos
{
    public class FormDto
    {
        public string Name { get; set; }
        public bool? MultipleValue { get; set; }
        public IEnumerable<object> Values { get; set; }
    }
}
