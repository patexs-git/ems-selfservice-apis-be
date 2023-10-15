using SelfService.Integration.Repositories.ExchangeServerRepository.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SelfService.Integration.Repositories.ExchangeServerRepository
{
    public interface IExchangeServerRepository
    {
        Task<bool> SendMailAsync(SendMailDto mailDto);
    }
}
