using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TrainingBudgetService.Dto
{
    public class ValidateSubmitOfTrainingBudgetRequest
    {
        [SwaggerSchema("Service Id")]
        public string ServiceId { get; set; }
        [SwaggerSchema("Form Code")]
        public string FormCode { get; set; }
        [SwaggerSchema("User Id")]
        public string UserId { get; set; }
        [SwaggerSchema("Is Other Choosen")]
        public bool IsOtherChoosen { get; set; }
        [SwaggerSchema("Course Object")]
        public CourseObject CourseObject { get; set; }
    }

    public class CourseObject
    {
        public string CourseDescription { get; set; }
        public string LearningObjectives { get; set; }
        public string Time { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string TotalDays { get; set; }
        public string CourseLanguage { get; set; }
        public string DeliveryMethod { get; set; }
        public string CourseLocation { get; set; }
        public string LocationType { get; set; }
        public string VendorName { get; set; }
        public string CourseEstimatedPrice { get; set; }
    }
    public class ValidateSubmitOfTrainingBudgetResponse
    {
        [SwaggerSchema("Is Valid Number Of Request In Progress")]
        public bool IsValidNumberOfRequestInProgress { get; set; }
        [SwaggerSchema("Is Valid Number Of Request In Current Year")]
        public bool IsValidNumberOfRequestInCurrentYear { get; set; }
        public string CourseGUID { get; set; }
    }
}
