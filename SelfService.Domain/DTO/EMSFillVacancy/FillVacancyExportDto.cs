using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EMSFillVacancy
{
    public class FillVacancyExportDto
    {
        public string Code { get; set; }
        public string TitleAr { get; set; }
        public string TitleEn { get; set; }
        //public string SectorCode { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        //public string SectorType { get; set; }
        //public string LocationCode { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public string StatusAr { get; set; }
        public string StatusEn { get; set; }
        public string RequestOrder { get; set; }
        public DateTime? RequestDate { get; set; }

    }
}
