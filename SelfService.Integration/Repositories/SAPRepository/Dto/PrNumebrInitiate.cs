using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.SAPRepository.Dto
{
    public class PrNumebrInitiate
    {
        public string PRNumber { get; set; }
        public string RFPNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreationDate { get; set; }
        public string TaskID { get; set; } = default!;
        public string UserEmail { get; set; }
        public string Step { get; set; } = null;
        public string PRRequestNumber { get; set; } = null;
        public string PORequestNumber { get; set; } = null;
        //public string ProjectCode { get; set; } = null;
        public string PONumber { get; set; } = null;

        public string Vendor { get; set; } = null;
        public Decimal NetValue { get; set; } = 0;
    }
}