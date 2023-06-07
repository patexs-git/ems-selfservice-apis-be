using System;
using System.Collections.Generic;
using System.Text;
using SelfService.Domain.DTOS.Common;

namespace SelfService.Domain.DTOS.MetaData
{
    public class SetMetaDataDto
    {
        public string RequestId { get; set; }
        public string Key { get; set; }
        public LocalizedKeyValue Values { get; set; }
    }
}
