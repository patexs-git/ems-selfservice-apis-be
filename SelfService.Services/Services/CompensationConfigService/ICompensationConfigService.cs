using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace SelfService.Services.Services.CompensationConfigService
{
  public  interface ICompensationConfigService
    {
        Task<ServiceOutput> SubmitFile(List<IFormFile> file);
    }
}
