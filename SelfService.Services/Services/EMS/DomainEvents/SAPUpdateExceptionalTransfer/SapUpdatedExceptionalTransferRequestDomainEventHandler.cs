using MediatR;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Enum;
using System.Threading;
using System.Threading.Tasks;

namespace SelfService.Services.Services.EMS.DomainEvents.SAPUpdateExceptionalTransfer
{
    public class SapUpdatedExceptionalTransferRequestDomainEventHandler : INotificationHandler<SapUpdatedExceptionalTransferRequestDomainEvent>
    {
        private readonly IPendingOnRepository _pendingOnRepository;
        private readonly IMediator _mediator;

        public SapUpdatedExceptionalTransferRequestDomainEventHandler(IPendingOnRepository pendingOnRepository, IMediator mediator)
        {
            _pendingOnRepository = pendingOnRepository;
            _mediator = mediator;
        }
        public async Task Handle(SapUpdatedExceptionalTransferRequestDomainEvent notification, CancellationToken cancellationToken)
        {
            if (notification == null) return;

            var requestPendingOn = await _pendingOnRepository.GetAsync(r => r.Id == notification.Task.Request.RequestPendingOnId);
            if (requestPendingOn == null) return;

            if ((requestPendingOn.PendingOnCode == PendingOn.EMSGoverner || requestPendingOn.PendingOnCode == PendingOn.Governor) && notification.Action.ActionCode == Action.Approve)
            {
                var command01 = new UpdateCompensationWhenGovernorApproveCommand();
                command01.Request = notification.Task?.Request;
                var result01 = await _mediator.Send(command01, cancellationToken);

                var command02 = new CreateNewPositionWhenGovernorApproveCommand();
                command02.Request = notification.Task?.Request;
                var result02 = await _mediator.Send(command02, cancellationToken);

                var command03 = new CreateEmployeeMovementWhenGovernorApproveCommand();
                command03.Request = notification.Task?.Request;
                command03.PositionCode = result02;
                var result03 = await _mediator.Send(command03, cancellationToken);
            }
        }

    }
}
