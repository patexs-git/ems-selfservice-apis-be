using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto
{
  public class VacanciesReqForHiring
    {
        public int Count { get; set; }
        public List<GetFilterVacanciesReqForHiringResponse> Data { get; set; }
    }
}
