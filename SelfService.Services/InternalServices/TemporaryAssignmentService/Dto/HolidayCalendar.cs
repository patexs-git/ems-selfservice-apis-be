using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService.Dto
{
    public class HolidayCalendar
    {
        public string StartDate { get; set; }
        public Name Name { get; set; }
    }

    public class Name
    {
        public string English { get; set; }
    }

    public class HolidayCalendarDto
    {
        public List<HolidayCalendar> HolidayCalendars { get; set; }
    }
}
