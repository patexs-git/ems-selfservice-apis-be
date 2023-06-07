using SelfService.Integration.Repositories.FlexeraRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.FlexeraRepository
{
    public interface IFlexeraRepository
    {
        Task<ServiceOutput> GetSoftwareName();
        Task<ServiceOutput> GetProductName(int softwareId);
        Task<ServiceOutput> GetDesktopName(string name); 
    }
}
