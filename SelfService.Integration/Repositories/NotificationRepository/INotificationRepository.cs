using System.Threading.Tasks;
using SelfService.Integration.Repositories.NotificationRepository.Dto;
using SelfService.Integration.Repositories.NotificationRepository.Dto.EMSDTO;

namespace SelfService.Integration.Repositories.NotificationRepository
{
    public interface INotificationRepository
    {
        Task<object> SendSurveyMail(SendSurveyMailRequest request);
        Task<object> SendEmailWithTemplate(SendDelegateMailRequest request);
        Task<object> SendEmailTemplate(SendEmailTemplateDto sendEmail);
        Task<object> SendNotificationInAppEmsService(NotificationInAppEmsServiceDto notificationInAppEmsServiceDto);
        Task<object> SendGenericEmailAsync(SendGenericEmailDto request);

    }
}
