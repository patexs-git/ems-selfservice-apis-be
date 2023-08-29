using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO
{
    public class ResubmitMultipleRequestsResponseDto
    {
        public int UpdatedRequestsCount { get; set; }
        public int NonUpdatedRequestsCount { get; set; }
        public List<string> UpdatedRequestsOrders { get; set; }
    }
}
