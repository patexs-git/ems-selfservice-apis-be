using MediatR;
using SelfService.Entities.Entities;
using Action = SelfService.Entities.Entities.Action;

namespace SelfService.Services.Services.EMS.DomainEvents.SAPUpdateExceptionalTransfer
{
    public class SapUpdatedExceptionalTransferRequestDomainEvent : INotification
    {
        public Task Task { get; set; }
        public Action Action { get; set; }
    }
}
