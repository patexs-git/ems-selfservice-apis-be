using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Surveys
{

    public class SurveyDetailsObject
    {
        public SurveyDetails Form { get; set; }
        public int NotAllowedReason { get; set; }


    }



    public partial class SurveyDetails
    {
        public string RequestOrder { get; set; }
        public string TicketId { get; set; }
        public Guid? RequestId { get; set; }
        public string ServiceName { get; set; }
        public object SurveyForm { get; set; }
        public Guid SurveyID { get; set; }
        public bool IsRejectedRequest { get; set; }
    }
}
