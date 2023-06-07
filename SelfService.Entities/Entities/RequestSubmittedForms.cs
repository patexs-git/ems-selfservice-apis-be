using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
  public  class RequestSubmittedForms : Entity
    {
        public Guid RequestId { get; set; }
        public string SubmittedRowDataJson { get; set; }
        public virtual Request Request { get; set; }
    }
}
