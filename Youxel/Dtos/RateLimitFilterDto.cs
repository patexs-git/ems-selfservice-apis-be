using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Dtos
{
    public class RateLimitFilterDto
    {
        public DateTime ExpiryDateTime { get; set; }
        public int Count { get; set; }

        public RateLimitFilterDto(DateTime expiryDateTime)
        {
            Count = 1;
            ExpiryDateTime = expiryDateTime;
        }
    }
}
