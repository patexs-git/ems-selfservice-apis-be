using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TrainingBudgetService.Dto
{
    public class TrainingBudgetDto
    {
        [SwaggerSchema("Start Date")]
        public DateTime StartDate { get; set; }
        [SwaggerSchema("End Date")]
        public DateTime EndDate { get; set; }
        [SwaggerSchema("Remaining Budget")]
        public string RemainingBudget { get; set; }
    }
}
