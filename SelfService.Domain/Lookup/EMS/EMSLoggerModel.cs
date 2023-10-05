using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup.EMS
{
    public class EMSLoggerModel
    {
        public dynamic Model { get; set; }
        public Exception Exception { get; set; }
    }
}
