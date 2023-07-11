using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TrainingBudgetService.Dto
{
    public class UpdateSavingDeductionsDecision
    {
        [SwaggerSchema("RequestType")]
        public string RequestType { get; set; }

        [SwaggerSchema("Action")]
        public string Action { get; set; }

        [SwaggerSchema("UserId")]
        public string UserId { get; set; }

        [SwaggerSchema("RequestOrder")]
        public string RequestOrder { get; set; }


        [SwaggerSchema("Reason")]
        public string Reason { get; set; }

    }
}
