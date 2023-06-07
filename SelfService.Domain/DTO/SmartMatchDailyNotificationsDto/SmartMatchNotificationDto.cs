using System;


namespace SelfService.Domain.DTO.SmartMatchDailyNotificationsDto
{
   public class SmartMatchNotificationDto
    {
        public Guid EmployeeId { get; set; }
        public Guid JobVacancyId { get; set; }
        public string EmployeeEmail { get; set; }
        public string Details { get; set; }
    }
}
