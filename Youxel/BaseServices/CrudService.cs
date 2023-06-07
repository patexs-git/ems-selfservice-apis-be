using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Youxel.BaseServices.Models;
using Youxel.Entities;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace Youxel.BaseServices
{
    public class CrudService<T, TDto, TGetDto> : CrudService<T, TDto, TGetDto, Guid?, Guid?>, ICrudService<T, TDto, TGetDto>
        where T : class
        where TDto : IEntityDto<Guid?>
        where TGetDto : IEntityDto<Guid?>
    {
        public CrudService(IServiceBaseParameter<T, Guid?> businessBaseParameter)
            : base(businessBaseParameter)
        {

        }
    }



    public class CrudService<T, TDto, TGetDto, TKey, TKeyDto>
        : ServiceResponse, ICrudService<T, TDto, TGetDto, TKey, TKeyDto>
        where T : class
        where TDto : IEntityDto<TKeyDto>
        where TGetDto : IEntityDto<TKeyDto>
    {
        protected readonly IRepository<T, TKey> Repository;
        protected readonly IUnitOfWork UnitOfWork;
        protected readonly IMapper Mapper;
        protected IHttpContextAccessor HttpContextAccessor;
        protected TokenClaimDto ClaimData { get; set; }

        protected internal CrudService(IServiceBaseParameter<T, TKey> businessBaseParameter)
        {
            HttpContextAccessor = businessBaseParameter.HttpContextAccessor;
            UnitOfWork = businessBaseParameter.UnitOfWork;
            Repository = businessBaseParameter.Repository;
            Mapper = businessBaseParameter.Mapper;
            var claims = HttpContextAccessor.HttpContext.User;
            ClaimData = new TokenClaimDto()
            {
                UserId = claims?.FindFirst(t => t.Type == "UserId")?.Value,
                Email = claims?.FindFirst(t => t.Type == "user")?.Value,
                UserFullEmail = claims?.FindFirst(t => t.Type == "UserEmail")?.Value,
                UserFullName = claims?.FindFirst(t => t.Type == "UserName")?.Value,
            };
        }

        protected void SetCreatedProperties(T entity)
        {
            var type = entity.GetType();
            var createdByIdProperty = type.GetProperty("CreatedById");
            if (createdByIdProperty != null) createdByIdProperty.SetValue(entity, ClaimData.UserId);
            var createdDateProperty = type.GetProperty("CreatedDate");
            if (createdDateProperty != null) createdDateProperty.SetValue(entity, DateTime.Now);
            var createdByProperty = type.GetProperty("CreatedByName");
            if (createdByProperty != null) createdByProperty.SetValue(entity, ClaimData.UserFullName);
        }

        protected void SetModifiedProperties(T entity)
        {
            var type = entity.GetType();
            var modifiedByIdProperty = type.GetProperty("ModifiedById");
            if (modifiedByIdProperty != null) modifiedByIdProperty.SetValue(entity, ClaimData.UserId);
            var modifiedDateProperty = type.GetProperty("ModifiedDate");
            if (modifiedDateProperty != null) modifiedDateProperty.SetValue(entity, DateTime.Now);
            var modifiedByProperty = type.GetProperty("ModifiedByName");
            if (modifiedByProperty != null) modifiedByProperty.SetValue(entity, ClaimData.UserFullName);
        }

        public virtual async Task<ServiceOutput> GetAllAsync(bool disableTracking = false)
        {
            var query = await Repository.GetAllAsync(disableTracking: disableTracking);
            var data = Mapper.Map<IEnumerable<T>, IEnumerable<TGetDto>>(query);
            return new ServiceOutput { Result = new Result { Data = data } };
        }

        public virtual async Task<ServiceOutput> AddAsync(TDto model)
        {
            T entity = Mapper.Map<TDto, T>(model);
            SetCreatedProperties(entity);
            Repository.Add(entity);
            int affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {
                return GetResponse(true);
            }
            else
            {
                return GetResponse(false);
            }
        }


        public virtual async Task<ServiceOutput> AddListAsync(List<TDto> model)
        {
            List<T> entities = Mapper.Map<List<TDto>, List<T>>(model);
            Repository.AddRange(entities);
            int affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {
                return GetResponse(true);
            }
            else
            {
                return GetResponse(false);
            }
        }

        public virtual async Task<ServiceOutput> UpdateAsync(TDto model)
        {
            T entityToUpdate = await Repository.FindAsync(model.Id);
            SetModifiedProperties(entityToUpdate);
            var newEntity = Mapper.Map(model, entityToUpdate);

            // changed by sayed
            //Repository.Update(entityToUpdate, newEntity);

            Repository.Update(newEntity);
            int affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {
                return GetResponse(true);
            }
            else
            {
                return GetResponse(false);
            }
        }

        public virtual async Task<ServiceOutput> DeleteAsync(Guid id)
        {

            var entityToDelete = await Repository.FindAsync(id);
            Repository.Delete(entityToDelete);
            int affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {
                return GetResponse(true);
            }
            else
            {
                return GetResponse(false);
            }
        }
        public virtual async Task<ServiceOutput> SoftDeleteAsync(Guid id)
        {
            var entityToDelete = await Repository.FindAsync(id);
            SetModifiedProperties(entityToDelete);
            //changed by sayed
            //Repository.RemoveLogical(entityToDelete);
            Repository.Delete(entityToDelete);

            int affectedRows = await UnitOfWork.CommitAsync();
            if (affectedRows > 0)
            {
                return GetResponse(true);
            }
            else
            {
                return GetResponse(false);
            }
        }

        public virtual async Task<ServiceOutput> GetByIdAsync(Guid id)
        {

            T query = await Repository.FindAsync(id);

            if (query == null)
            {
                throw new EntityNotFoundException(id.ToString());
            }

            var data = Mapper.Map<T, TGetDto>(query);

            return GetResponse(data);

        }


    }
}