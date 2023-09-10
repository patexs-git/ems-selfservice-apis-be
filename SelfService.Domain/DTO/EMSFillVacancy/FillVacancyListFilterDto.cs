using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EMSFillVacancy
{
    public class FillVacancyListFilterDto
    {
        public int? Skip { get; set; }
        public int? Take { get; set; }
        public string Location { get; set; }
        public string Sector { get; set; }
        public string[] Status { get; set; }
        public string[] VacancyList { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string SearchTxt { get; set; }
    }
}
