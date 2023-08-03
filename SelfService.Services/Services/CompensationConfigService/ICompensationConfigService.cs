using System.Threading.Tasks;
using Youxel.BaseServices.Models;

using SelfService.Domain.DTO.Attatchment;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace SelfService.Services.Services.CompensationConfigService
{
  public  interface ICompensationConfigService
    {
        Task<ServiceOutput> SubmitFile(UploadFileRequest file);
        Task<ServiceOutput> GetcomConfig();
    }
}
