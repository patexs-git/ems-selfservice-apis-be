using SelfService.Services.Services.UserFavoriteService.Dto;
using System;
using System.Linq;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.UserFavoriteService
{
    public class UserFavoriteService : CrudService<Entities.Entities.UserFavoriteService, AddUserFavoriteServiceDto, UserFavoriteServiceDto>, IUserFavoriteService
    {
        public UserFavoriteService(IServiceBaseParameter<Entities.Entities.UserFavoriteService, Guid?> parameters) : base(parameters)
        {
        }

        public override async Task<ServiceOutput> AddAsync(AddUserFavoriteServiceDto model)
        {
            var entity = await Repository.GetAsync(x => x.UserId == ClaimData.Email && x.ServiceId == model.ServiceId);
            if (entity == null)
            {
                entity = new Entities.Entities.UserFavoriteService
                {
                    UserId = ClaimData.Email,
                    CreatedById = ClaimData.Email,
                    ServiceId = model.ServiceId,
                    IsFavorite = model.IsFavorite,
                    ModifiedById = ClaimData.Email,
                    ModifiedDate = DateTime.UtcNow
                };

                await Repository.AddAsync(entity);
                await UnitOfWork.CommitAsync();
                return GetResponse(true, "SUCCESS_01");
            }
            // in case its exist update it
            entity.IsFavorite = model.IsFavorite;
            entity.ModifiedDate = DateTime.UtcNow;
            entity.ModifiedById = ClaimData.Email;
            await Repository.UpdateAsync(entity);
            await UnitOfWork.CommitAsync();
            return GetResponse(true, model.IsFavorite ? "SUCCESS_01" : "SUCCESS_02");
        }

        public async Task<ServiceOutput> AddService(AddUserFavoriteServiceDto model)
        {
            var userId = ClaimData.Email;
            if (model.IsFavorite)
            {
                var userServices = (await Repository.FindAllAsync(s => s.UserId == userId && s.IsFavorite)).ToList();
                if (userServices.Any() && userServices.Count >= 7)
                    return GetResponse(null, "ERR_Internal_31", false);
            }

            var entity = await Repository.GetAsync(x => x.UserId == userId && x.ServiceId == model.ServiceId);
            if (entity == null)
            {
                entity = new Entities.Entities.UserFavoriteService
                {
                    UserId = userId,
                    CreatedById = userId,
                    ServiceId = model.ServiceId,
                    IsFavorite = model.IsFavorite,
                    ModifiedById = userId,
                    ModifiedDate = DateTime.UtcNow
                };

                await Repository.AddAsync(entity);
                await UnitOfWork.CommitAsync();
                return GetResponse(true, "SUCCESS_01");
            }
            // in case its exist update it
            entity.IsFavorite = model.IsFavorite;
            entity.ModifiedDate = DateTime.UtcNow;
            entity.ModifiedById = userId;
            await Repository.UpdateAsync(entity);
            await UnitOfWork.CommitAsync();
            return GetResponse(true, model.IsFavorite ? "SUCCESS_01" : "SUCCESS_02");
        }
    }
}
