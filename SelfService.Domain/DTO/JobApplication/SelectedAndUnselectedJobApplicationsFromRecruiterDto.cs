using System;
using System.Collections.Generic;

namespace SelfService.Domain.DTO.JobApplication
{
    public class SelectedAndUnselectedJobApplicationsFromRecruiterDto
    {
        public string JobVacancyRequestOrder { get; set; }
        public string BpmTaskId { get; set; }
        public List<Guid> SelectedApplicationIds { get; set; }
        public List<UnselectedJobApplicationFromRecruiterDetails> UnselectedApplications { get; set; }
    }
    public class UnselectedJobApplicationFromRecruiterDetails
    {
        public Guid ApplicationId { get; set; }
        public string ReasoneForUnselected { get; set; }
    }
}
