using System;

namespace SelfService.Domain.DTOS.Service
{
    public class UpdateServiceDto
    {
        public Guid Id { get; set; }
        public string DescriptionEn { get; set; }
        public string DescriptionAr { get; set; }
    }
}
