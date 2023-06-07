using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
  public  class RequestsMonitor : Entity
    {
        public string RequestOrder { get; set; }
        public Guid RequestId{ get; set; }
        public string Status { get; set; }
        public int NumberOfRetry { get; set; }
        public DateTime? CreateDate { get; set; } = DateTime.Now;
        public DateTime? ModifiDate { get; set; } = DateTime.Now;

    }
}
