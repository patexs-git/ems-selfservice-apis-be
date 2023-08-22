using SelfService.Integration.Repositories.FlexeraRepository.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Integration.Repositories.AssetsRepository
{
    public interface IAssetsRepository
    {
        Task<ServiceOutput> GetAssets(string userName);
    }
}
