using MediatR;
using System.Threading.Tasks;

namespace SelfService.Domain.DomainEvents
{
    public interface IDomainEventManager
    {
        void AddDomainEvent(INotification eventItem);
        void RemoveDomainEvent(INotification eventItem);
        void ClearDomainEvents();
        Task<(bool, string)> DispatchDomainEvents();
    }
}
