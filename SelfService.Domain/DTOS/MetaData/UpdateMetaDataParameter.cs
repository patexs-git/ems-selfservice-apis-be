using System.Collections.Generic;
using SelfService.Domain.DTOS.Common;

namespace SelfService.Domain.DTOS.MetaData
{
    public class UpdateMetaDataParameter
    {
        public string RequestId { get; set; }
        public List<KeyValue> Keys { get; set; }
    }
}
