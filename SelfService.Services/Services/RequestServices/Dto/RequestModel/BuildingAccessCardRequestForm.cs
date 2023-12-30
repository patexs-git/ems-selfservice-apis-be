using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto.RequestModel
{
    public class BuildingAccessCardRequestForm
    {
        public string accessType { get; set; }
        public string requestType { get; set; }
        public List<AttachedDto> attachments { get; set; }
        public DateTime? cardExpiryDateContractor { get; set; }
        public List<DateTime?> dateRangeTrainee { get; set; }
    }
}
