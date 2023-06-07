using MediatR;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.OracleRepository;
using SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest;
using System.Threading;
using System.Threading.Tasks;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Action = SelfService.Domain.Enum.Action;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Services.Services.AdminDashboard.DomainEvents.AdminDashboardUpdated
{
    public class UpdateDashboardWhenTaskUpdatedDomainEventHandler : INotificationHandler<AdminDashboardUpdatedDomainEvent>
    {
        private readonly IAdminDashboardRequestRepository _adminDashboardRequestRepository;
        private readonly IOracleRepository _oracleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly Language _language;

        public UpdateDashboardWhenTaskUpdatedDomainEventHandler(IAdminDashboardRequestRepository adminDashboardRequestRepository, IOracleRepository oracleRepository, IUnitOfWork unitOfWork)
        {
            _adminDashboardRequestRepository = adminDashboardRequestRepository;
            _oracleRepository = oracleRepository;
            _unitOfWork = unitOfWork;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
              ? Language.En
              : Language.Ar;
        }
        public async Task Handle(AdminDashboardUpdatedDomainEvent notification, CancellationToken cancellationToken)
        {
            if (notification == null)
                return;

            if (notification.Action.ActionCode != Action.HighRisk && notification.Action.ActionCode != Action.LowRisk)
                return;

            var adminDashboardRequest = await _adminDashboardRequestRepository.GetAsync(c => c.RequestId == notification.Task.RequestId);
            if (adminDashboardRequest == null)
                return;

            //set CategoryKey value with the same value of action code
            adminDashboardRequest.MedicalRiskStatusCode = notification.Action.ActionCode;
            adminDashboardRequest.MedicalRiskStatusName = _language == Language.En ? notification.Action.LabelEn : notification.Action.LabelAr;

            await _adminDashboardRequestRepository.UpdateAsync(adminDashboardRequest);
            await _unitOfWork.CommitAsync();

            await UpdateMedicalRiskForSpecialCircumstancesTransferRequestInOracle(adminDashboardRequest);
            return;
        }
        private async Task<bool> UpdateMedicalRiskForSpecialCircumstancesTransferRequestInOracle(AdminDashboardRequestList request)
        {
            var dto = new UpdateMedicalRiskForSpecialCircumstancesTransferRequestDto()
            {
                RequstOrder = request.RequestOrder,
                MedicalRiskStatusCode = request.MedicalRiskStatusCode,
                MedicalRiskStatusName = request.MedicalRiskStatusName,
            };

            return await _oracleRepository.UpdateMedicalRiskForSpecialCircumstancesTransferRequest(dto);
        }

    }
}
