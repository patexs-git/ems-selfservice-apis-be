using MediatR;
using SelfService.Entities.Entities;

namespace SelfService.Services.Services.JobApplication.DomainEvents.JobApplicationCreated
{
    public class JobApplicationCreatedDomainEvent : INotification
    {
        public JobVacancy JobVacancy { get; set; }
        public Request Request { get; set; }
    }
}
