using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.ExchangeServerRepository.Dtos
{
    public class SendMailDto
    {
        public List<string> RequiredAttendees { get; set; }
        public List<string> OptionalAttendees { get; set; }
        public int Period { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Subject { get; set; }
        public string Location { get; set; }
        public string Body { get; set; }
        public string WebexLink { get; set; }
    }
}
