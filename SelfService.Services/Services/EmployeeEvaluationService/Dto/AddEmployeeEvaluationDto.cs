using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.EmployeeEvaluationService.Dto
{
   public class AddEmployeeEvaluationDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string EmployeeId { get; set; }
        public string Evaluation { get; set; }
        public string EvaluationYear { get; set; }
        public DateTime? EvaluationDate { get; set; }
    }
}
