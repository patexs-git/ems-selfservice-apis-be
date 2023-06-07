using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TrainingBudgetService.Dto
{
    public class UpdateEmployeeRequestBudget
    {
        [SwaggerSchema("courseId")]
        public string CourseId { get; set; }
        [SwaggerSchema("UserId")]
        public string UserId { get; set; }
        [SwaggerSchema("trainingBudgetId")]
        public string TrainingBudgetId { get; set; }
        [SwaggerSchema("requestOrder")]
        public string RequestOrder { get; set; }
        [SwaggerSchema("isCanceled")]
        public bool IsCanceled { get; set; }
        [SwaggerSchema("tripEstimatedPrice")]
        public string TripEstimatedPrice { get; set; } = null;
    }
}
