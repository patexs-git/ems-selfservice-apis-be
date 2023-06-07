using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
  public  class EmployeeEvaluation :Entity
    {
        public string EmployeeId { get; set; }
        public string Rating{ get; set; }
        public string Description { get; set; }
        public string EvaluationYear { get; set; }
        public string TemplateName { get; set; }
        public DateTime? EvaluationDate { get; set; }

    }
}
