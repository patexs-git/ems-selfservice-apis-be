using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto
{
  public  class VacanciesPosted
    {
        public int Count { get; set; }
        public List<GetFilterVacanciesPostedResponse> Data { get; set; }
    }
}
