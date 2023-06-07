using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Entities.Entities
{
    public class ServiceCategory
    {
        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
