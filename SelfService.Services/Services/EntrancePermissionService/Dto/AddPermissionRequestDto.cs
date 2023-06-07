

using System;
using ServiceStack.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.Entities;

namespace SelfService.Services.Services.EntrancePermissionService.Dto
{
   public class AddPermissionRequestDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        [Required]
        public string RequestOrder { get; set; }
        [Required]
        public string VisitorName { get; set; }
        [Required]
        public string NationalIdIqamaId { get; set; }
        [Required]
        public string MobileNumber { get; set; }
        [Required]
        public string CompanyName { get; set; }
        [Required]
        public string VisitReason { get; set; }
        [Required]
        public string VisitTime { get; set; }
        [Required]
        public string Department { get; set; }
        [Required]
        public string EmployeeName { get; set; }
        [Required]
        public string EmployeeMail { get; set; }
        [Required]
        public string BuildingNumber { get; set; }
        [Required]
        public string FloorNumber { get; set; }
        [Required]
        public string NumberOfDays { get; set; }
        public string Location { get; set; }
        [Required]
        public DateTime VisitDateTimeFrom { get; set; }
        [Required]
        public DateTime VisitDateTimeTo { get; set; }
        public int? StatusId { get; set; }
       
    }
}
