using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Entities
{
    public interface IAudited
    {
        string ModifiedByName { get; set; }
        string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
