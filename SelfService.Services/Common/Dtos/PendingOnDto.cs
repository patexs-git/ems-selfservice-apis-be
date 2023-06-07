using System;

namespace SelfService.Services.Common.Dtos
{
    public class PendingOnDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string PendingOnCode { get; set; }
    }
}
