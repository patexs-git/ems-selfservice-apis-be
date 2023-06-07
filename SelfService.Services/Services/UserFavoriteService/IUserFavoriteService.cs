using SelfService.Services.Services.UserFavoriteService.Dto;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.UserFavoriteService
{
    public interface IUserFavoriteService : ICrudService<UserFavoriteService, AddUserFavoriteServiceDto, UserFavoriteServiceDto>
    {
        Task<ServiceOutput> AddService(AddUserFavoriteServiceDto model);
    }
}
