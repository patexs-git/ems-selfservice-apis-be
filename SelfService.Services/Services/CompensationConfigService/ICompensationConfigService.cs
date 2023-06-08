using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Microsoft.AspNetCore.Http;

namespace SelfService.Services.Services.CompensationConfigService
{
  public  interface ICompensationConfigService
    {
        Task<ServiceOutput> SubmitFile(IFormFile file);
    }
}
