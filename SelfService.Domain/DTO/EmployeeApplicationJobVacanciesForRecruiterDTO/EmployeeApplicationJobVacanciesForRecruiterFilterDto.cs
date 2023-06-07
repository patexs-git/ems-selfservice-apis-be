using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmployeeApplicationJobVacanciesForRecruiterDTO
{
   public class EmployeeApplicationJobVacanciesForRecruiterFilterDto
    {
        public string JobVacancyRequestOrder { get; set; }
        public string LocationId { get; set; }
        public ScoreDto Score { get; set; }
        public string EmployeeEmail { get; set; }
        public string JobTitelId { get; set; }
        public int? Skip { get; set; }
        public int? Take { get; set; }
    }
    public class ScoreDto
    {
        public int? FromScore { get; set; }
        public int? ToScore { get; set; }
        public string ScoreName { get; set; }
    }
}
