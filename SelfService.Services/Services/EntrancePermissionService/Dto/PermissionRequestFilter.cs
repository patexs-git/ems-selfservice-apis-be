using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EntrancePermissionService.Dto
{
  public  class PermissionRequestFilter
    {
        public string SearchParameter { get; set; }
        public DateTime? VisitDateTimeFrom { get; set; }
        public DateTime? VisitDateTimeTo { get; set; }

        public DateTime? CheckInOutDate { get; set; }
    }
}
