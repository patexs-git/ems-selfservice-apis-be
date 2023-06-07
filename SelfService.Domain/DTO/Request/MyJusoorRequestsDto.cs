using System.ComponentModel.DataAnnotations;

namespace SelfService.Domain.DTO.Request
{
    public class MyJusoorRequestsDto
    {
        [Key]
        public int StatusId { get; set; }
        public string StatusCode { get; set; }
        public string StatusName { get; set; }
        public string StatusColor { get; set; }
        public int Count { get; set; }
      
    }
}
