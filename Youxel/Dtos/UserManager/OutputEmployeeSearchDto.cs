using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Dtos.UserManager
{
    public class OutputEmployeeSearchDto
    {
        public IEnumerable<EmployeeSearchDto> Employees { get; set; }

        public int Count { get; set; }

        public string SkipToken { get; set; }
    }
}
