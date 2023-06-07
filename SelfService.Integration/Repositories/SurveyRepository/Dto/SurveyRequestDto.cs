using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.SurveyRepository.Dto
{
   public class SurveyRequestDto
    {
        public string requestNumber { get; set; }
        public string comment { get; set; }
        public string satisfaction { get; set; }
    }
}
