using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO
{
    public class UpdateRequestStatusDto
    {
        public string RequestOrder { get; set; }
        public string ItRequestId { get; set; }
        public string StatusAr { get; set; }
        public string StatusEn { get; set; }
        public string NextApprover { get; set; }
        public string CurrentApprover { get; set; }
        public string PendingOn { get; set; }
        public string PendingOnName { get; set; }
        public string PendingOnNameAr { get; set; }
        public string PendingOnEmployeeEmail { get; set; }
        public string StatusCategorize { get; set; }
        public string RequesterName { get; set; }
        public string RequesterRoleAr { get; set; }
        public string RequesterRoleEn { get; set; }
        public string Comment { get; set; }

    }
}
