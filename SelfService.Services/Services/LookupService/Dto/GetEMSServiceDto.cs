using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.LookupService.Dto
{
    public class GetEMSServiceDto
    {
        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public List<GetEMSGroup> EMSGroups { get; set; }
    }
    public class GetEMSGroup
    {
        public Guid Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string Code { get; set; }
    }
}
