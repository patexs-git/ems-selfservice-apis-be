using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class SelectedJobApplicationsFromRecruiterDto
    {
        public string JobVacancyRequestOrder { get; set; }
        public List<Guid> ApplicationIds { get; set; }
    }
}
