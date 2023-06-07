using MediatR;
using SelfService.Entities.Entities;
using Action = SelfService.Entities.Entities.Action;

namespace SelfService.Services.Services.EMS.DomainEvents.SapUpdatedInSpecialTransferRequest
{
    public class SapUpdatedInSpecialTransferRequestDomainEvent : INotification
    {
        public Task Task { get; set; }
        public Action Action { get; set; }
    }
}
