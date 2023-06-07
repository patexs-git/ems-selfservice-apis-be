using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Dtos.RequestAndResponse;

namespace Youxel.BaseServices.Models
{
    public class PaginationResult:Result
    {
        public long TotalCount { get; set; }

        public long PagesCount { get; set; }
    }
}
