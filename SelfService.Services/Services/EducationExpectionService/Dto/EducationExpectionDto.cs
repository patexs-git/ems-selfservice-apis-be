using System;
using Youxel.Entities;

namespace SelfService.Services.Services.EducationExpectionService.Dto
{
    public class EducationExpectionDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string EmployeeId { get; set; }
        public decimal Amount { get; set; }
    }
}
