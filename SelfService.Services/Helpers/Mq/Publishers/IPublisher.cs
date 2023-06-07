using SelfService.Domain.DTOS.Common;

namespace SelfService.Services.Helpers.Mq.Publishers
{
    public interface IPublisher
    {
        void Publish<T>(T data ,string  queueName, KeyValue filter = null);
    }
}
