using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EMSFillVacancy
{
    public class FillVacancyUpdateRequestDto
    {
        public string RequestOrder { get; set; }
        public int? StatusId { get; set; }
        public Guid? RequestPendingOnId { get; set; }
        public bool? HasFinancialImpact { get; set; }
        public string FutureManagerId { get; set; }
        public string FutureManagerName { get; set; }
        public DateTime? EffectiveDate { get; set; }
    }
}
