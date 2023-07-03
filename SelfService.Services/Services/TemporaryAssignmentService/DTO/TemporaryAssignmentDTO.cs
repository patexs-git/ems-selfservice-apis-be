using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.InternalServices.TemporaryAssignmentService.DTO
{
    public class TemporaryAssignmentDTO : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public int MaxNumberOfTransfer { get; set; }
        public int MaxWorkDayOfTransfer { get; set; }
    }
}
