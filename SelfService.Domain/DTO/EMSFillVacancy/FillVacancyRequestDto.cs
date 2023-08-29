using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EMSFillVacancy
{
    public class FillVacancyRequestDto
    {
        public string RequestOrder { get; set; }
        public Guid? RequestId { get; set; }
        public int? StatusId { get; set; }
        public string VacancyCode { get; set; }
        public string VacancyGrade { get; set; }
        public string VacancyJobTitleCode { get; set; }
        public string VacancyJobTitleEN { get; set; }
        public string VacancyJobTitleAR { get; set; }
        public Guid? RequestPendingOnId { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequesterName { get; set; }
        public string SectorCode { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string LocationCode { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }


    }
}
