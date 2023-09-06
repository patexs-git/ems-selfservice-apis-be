using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.IRService
{
   public interface IIRRequestService
    {
        Task<ServiceOutput> GetByIdAsync(Guid id);
        Task<ServiceOutput> GetBusinessOwners();
    }
}
