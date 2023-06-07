using MediatR;
using SelfService.Entities.Entities;
using Action = SelfService.Entities.Entities.Action;

namespace SelfService.Services.Services.AdminDashboard.DomainEvents.AdminDashboardUpdated
{
    public class AdminDashboardUpdatedDomainEvent : INotification
    {
        public Task Task { get; set; }
        public Action Action { get; set; }
    }
}
