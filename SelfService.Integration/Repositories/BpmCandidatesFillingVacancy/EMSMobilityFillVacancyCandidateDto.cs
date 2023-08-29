using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmCandidatesFillingVacancy
{
    public class EMSMobilityFillVacancyCandidateDto
    {
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public decimal TotaleScore { get; set; }
    }
}
