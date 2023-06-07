using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.Entities;
using Youxel.BaseServices.Models;

namespace Youxel.BaseServices
{

    public interface ICrudService<T, TDto, TGetDto>: ICrudService<T, TDto, TGetDto, Guid?, Guid?>
        where T : class
        where TDto : IEntityDto<Guid?>
        where TGetDto : IEntityDto<Guid?>
    {

    }
    public interface ICrudService<T, TDto, TGetDto, TKey , TKeyDto>
        where T : class
        where TDto : IEntityDto<TKeyDto>
        where TGetDto : IEntityDto<TKeyDto>
    {
        Task<ServiceOutput> GetAllAsync(bool disableTracking = false);
        Task<ServiceOutput> AddAsync(TDto model);
        Task<ServiceOutput> AddListAsync(List<TDto> model);
        Task<ServiceOutput> UpdateAsync(TDto model);
        Task<ServiceOutput> DeleteAsync(Guid id);
        Task<ServiceOutput> SoftDeleteAsync(Guid id);
        Task<ServiceOutput> GetByIdAsync(Guid id);
    }
}