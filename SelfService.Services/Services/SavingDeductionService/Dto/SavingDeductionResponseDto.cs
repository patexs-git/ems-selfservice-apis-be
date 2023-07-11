using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SavingDeductionService.Dto
{
    public class SavingDeductionResponseDto
    {
        public bool Result { get; set; }
        public string Message { get; set; }
        public SavingDeductionDto SavingDeductionDto { get; set; }
        public SavingDeduction SavingDeduction { get; set; }
    }
}
