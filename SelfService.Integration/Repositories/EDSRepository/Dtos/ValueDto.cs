using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EDSRepository.Dtos
{
    public class ValueDto
    {
        public Guid? Id { get; set; }
        public string Code { get; set; }
        public Guid? ListGroupId { get; set; }
        public string Name { get; set; }
        public string NameEN { get; set; }
        public string NameAR { get; set; }
        public string Icon { get; set; }
    }
}
