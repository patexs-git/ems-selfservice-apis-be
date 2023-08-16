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
        
    }
}
