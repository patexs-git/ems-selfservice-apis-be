using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TemporaryAssignmentConfiguration: BaseEntity<Guid>
    {
        public int MaxNumberOfTransfer { get; set; }
        public int MaxWorkDayOfTransfer { get; set; }
    }
}
