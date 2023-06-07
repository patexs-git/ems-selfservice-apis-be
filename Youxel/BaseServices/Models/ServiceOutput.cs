using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.BaseServices.Models
{
    public class ServiceOutput
    {
        public string MessageCode { get; set; }
        public bool Success { get; set; }
        public Result Result { get; set; }
    }
}
