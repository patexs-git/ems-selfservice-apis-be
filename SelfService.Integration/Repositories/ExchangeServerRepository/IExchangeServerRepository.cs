using SelfService.Integration.Repositories.ExchangeServerRepository.Dtos;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.ExchangeServerRepository
{
    public interface IExchangeServerRepository
    {
        Task<string> SendMailAsync(SendMailDto mailDto);
        Task<string> ReSendMailAsync(SendMailDto mailDto, string meetingId);
    }
}
