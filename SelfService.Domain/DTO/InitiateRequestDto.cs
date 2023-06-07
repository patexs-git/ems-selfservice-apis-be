using System.Collections.Generic;

namespace SelfService.Domain.DTO
{
    public class InitiateRequestDto 
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<dynamic> value { get; set; }
        public string type { get; set; }
        public string label { get; set; }
        public bool? multipleValue { get; set; }
        public string SubmitUser { get; set; }
    }

}
