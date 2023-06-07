using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SelfService.Integration.Repositories.NotificationRepository.Dto.EMSDTO
{
    public class NotificationInAppEmsServiceDto
    {
        public string Type { get; set; }
        public List<string> UserEmailLs { get; set; }
        public NotificationInApp NotificationInApp { get; set; }
    }
    public class NotificationInApp
    {
        [Required, MinLength(3), MaxLength(500)]
        public string MessageAr { get; set; }
        [Required, MinLength(3), MaxLength(500)]
        public string MessageEn { get; set; }
    }
}
