using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MoreLinq.Extensions;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.CategoryService.Dto;
using SelfService.Services.Services.CategoryService.Dto.Parameters;
using SelfService.Services.Services.SelfServicesService.Dto;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.Exceptions;

namespace SelfService.Services.Services.CategoryService
{
    public class CategoryService : CrudService<Category, AddCategoryDto, CategoryDto>, ICategoryService
    {
        private readonly string _language;
        private readonly MicroServicesUrls _urls;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IUserCacheService _userCacheService;
        //private readonly ILogger<CategoryService> _logger;


        public CategoryService(IServiceBaseParameter<Category, Guid?> parameters, MicroServicesUrls urls, ISelfServiceValidation selfServiceValidation, IConfiguration configuration, IUserCacheService userCacheService/*, ILogger<CategoryService> logger*/) : base(
            parameters)
        {
            _urls = urls;
            _selfServiceValidation = selfServiceValidation;
            _configuration = configuration;
            _userCacheService = userCacheService;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            //_logger = logger;
        }

        public override async Task<ServiceOutput> GetAllAsync(bool disableTracking = false)
        {
            var query = (await Repository.FindAllAsync(x => x.ParentId == null && !x.IsDeleted,
                include: src => src.Include(sb => sb.SubCategories)
                    .ThenInclude(s => s.Services), orderBy: x => x.OrderBy(o => o.Order),
                disableTracking: false)).ToList();
            var data = Mapper.Map<IEnumerable<Category>, List<CategoryDto>>(query);
            foreach (var item in query)
            {
                var serviceCount =
                    item.SubCategories.Sum(subCategory =>
                        subCategory.Services.Count(x => x.IsActive && x.IsListed == true && !x.HasSubService));
                data.First(x => x.Id == item.Id).NumberOfServices = serviceCount;
                data.First(x => x.Id == item.Id).ImageUrl =
                    item.ImageUrl = _urls.GetAttachmentById + "/" + item.ImageUrl;
            }

            var filtered = data.Where(r => r.NumberOfServices > 0);
            // Added By Mina victor To disable All Categories not have services depend on Hossam Requirements 
            return GetResponse(filtered);

            //return GetResponse(data);
        }

        public async Task<ServiceOutput> GetAllParentCategoriesForAdmin(bool disableTracking = false)
        {
            var query = (await Repository.FindAllAsync(x => x.ParentId == null,
                include: src => src.Include(sb => sb.SubCategories)
                    .ThenInclude(s => s.Services), orderBy: x => x.OrderBy(o => o.Order),
                disableTracking: false)).ToList();
            var data = Mapper.Map<IEnumerable<Category>, List<CategoryDto>>(query);
            foreach (var item in query)
            {
                var serviceCount =
                    item.SubCategories.Sum(subCategory =>
                        subCategory.Services.Count(x => x.IsActive && x.IsListed == true));
                data.First(x => x.Id == item.Id).NumberOfServices = serviceCount;
                data.First(x => x.Id == item.Id).ImageUrl =
                    item.ImageUrl = _urls.GetAttachmentById + "/" + item.ImageUrl;
            }

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<CategoryFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var (categoriesCount, categories) = await Repository.FindPagedAsync(PredicateBuilderFunction(filter.Filter, true),
                offset, limit, filter.OrderByValue);
            var data = Mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDto>>(categories);
            foreach (var item in data)
            {
                item.ImageUrl = _urls.GetAttachmentById + "/" + item.ImageUrl;
            }
            return GetPaginatedResponse(data, categoriesCount,
                Convert.ToInt32(Math.Ceiling((double)categoriesCount / limit)));
        }


        public async Task<ServiceOutput> GetAllSubCategoryPagedAsync(BaseParam<CategoryFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var query = await Repository.FindPagedAsync(PredicateBuilderFunction(filter.Filter, false), offset, limit,
                filter.OrderByValue, include: src => src.Include(s => s.Parent));
            var data = Mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDto>>(query.Item2);
            foreach (var item in data)
            {
                item.ImageUrl = _urls.GetAttachmentById + "/" + item.ImageUrl;
            }
            return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        }


        public async Task<ServiceOutput> GetBySubCategoryAsync(Guid? parentCategoryId, string userEmail)
        {
            IEnumerable<Category> categories;
            Func<IQueryable<Category>, IIncludableQueryable<Category, object>> includeFunc = src =>
                src.Include(s => s.Services).ThenInclude(s => s.SubServices)
                    .Include(s => s.Services).ThenInclude(s => s.VisibilityManagements)
                    .Include(p => p.Parent);
            Func<IQueryable<Category>, IOrderedQueryable<Category>> orderByFunc = x => x.OrderBy(o => o.Order);
            if (parentCategoryId != null)
                categories = (await Repository.FindAllAsync(x => x.ParentId == parentCategoryId && x.Services.Any(),
                    include: includeFunc, orderBy: orderByFunc)).ToList();
            else
                categories = (await Repository.FindAllAsync(x => x.ParentId != null && x.Services.Any(),
                    include: includeFunc, orderBy: orderByFunc)).ToList();


            EmployeeInfoDto userDetails = categories.Any() ? await _userCacheService.RestoreUserFromCache(userEmail , Language.En) : null;

            foreach (var item in categories)
            {
                var services = item.Services.Where(x => x.CategoryId == item.Id && x.IsActive && x.ParentId == null &&
                                                        (x.HasSubService == false ||
                                                         x.HasSubService && x.SubServices.Any())).ToList();

                services = await _selfServiceValidation.ValidateServicesVisibility(userDetails, services);
                item.Services = new Collection<Service>(services);

                item.ImageUrl = _urls.GetAttachmentById + "/" + item.ImageUrl;

                foreach (var service in item?.Services)
                {
                    service.ImageUrl =
                        _urls.GetAttachmentById + "/" + service.ImageUrl;
                    service.ImageUrlPng =
                        _urls.GetAttachmentById + "/" + service.ImageUrlPng;
                    service.ActiveImageUrl =
                        _urls.GetAttachmentById + "/" + service.ActiveImageUrl;
                }
            }


            var data = Mapper.Map<IEnumerable<Category>, List<SubCategoryDto>>(categories.Where(r => r.Services.Count > 0));
            foreach (var dto in data) dto.Services = await CheckFavoriteService(dto.Services);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetSubCategoriesAsync(Guid? parentCategoryId)
        {
            IEnumerable<Category> categories;
            if (parentCategoryId != null)
                categories = (await Repository.FindAllAsync(x => x.ParentId == parentCategoryId,
                    include: src => src.Include(s => s.Services).Include(p => p.Parent),
                    orderBy: x => x.OrderBy(o => o.Order))).ToList();
            else
                categories = (await Repository.FindAllAsync(x => x.ParentId != null,
                    include: src => src.Include(s => s.Services).Include(p => p.Parent),
                    orderBy: x => x.OrderBy(o => o.Parent.Order))).ToList();
            var data = Mapper.Map<IEnumerable<Category>, List<SubCategoryDto>>(categories);
            foreach (var category in categories)
            {
                data.First(x => x.Id == category.Id).ImageUrl = _urls.GetAttachmentById + "/" + category.ImageUrl;
                foreach (var service in category.Services)
                {
                    data.First(x => x.Id == category.Id)
                            .Services.First(x => x.Id == service.Id).ImageUrl =
                        _urls.GetAttachmentById + "/" + service.ImageUrl;
                    data.First(x => x.Id == category.Id)
                            .Services.First(x => x.Id == service.Id).ImageUrlPng =
                        _urls.GetAttachmentById + "/" + service.ImageUrlPng;
                    data.First(x => x.Id == category.Id)
                            .Services.First(x => x.Id == service.Id).ActiveImageUrl =
                        _urls.GetAttachmentById + "/" + service.ActiveImageUrl;
                }
            }

            foreach (var dto in data)
            {
                dto.Services = dto.Services.ToList();
            }

            return GetResponse(data);
        }

        public override async Task<ServiceOutput> SoftDeleteAsync(Guid id)
        {
            var query = (await Repository.FindAllAsync(x => x.ParentId == id)).ToList();

            var queryCategories =
                (await Repository.FindAllAsync(x => x.Id == id, include: src => src.Include(e => e.Services)))
                .FirstOrDefault();

            if (query.Count > 0) return GetResponse(null, "ERR_INT_08", false);
            if (queryCategories != null && queryCategories.Services.Any())
                return GetResponse(null, "ERR_INT_09", false);
            var entityToDelete = await Repository.FindAsync(id);
            if (entityToDelete is null) throw new EntityNotFoundException($"{id}");
            SetModifiedProperties(entityToDelete);
            Repository.RemoveLogical(entityToDelete);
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

        private Expression<Func<Category, bool>> PredicateBuilderFunction(CategoryFilter filter, bool parent)
        {
            var predicate = PredicateBuilder.New<Category>(true);
            predicate = predicate.And(b => b.IsDeleted == false);
            if (parent)
            {
                predicate = predicate.And(b => b.ParentId == null);
            }
            else
            {
                predicate = predicate.And(b => b.ParentId != null);
            }
            if (!string.IsNullOrWhiteSpace(filter?.NameEn))
                predicate = predicate.And(b => b.NameEn.ToLower().Contains(filter.Name.ToLower()));
            if (filter?.ParentId != null) predicate = predicate.And(b => b.ParentId == filter.ParentId);
            if (filter?.Id != null) predicate = predicate.And(b => b.Id == filter.Id);
            if (!string.IsNullOrWhiteSpace(filter?.Name))
                predicate = _language == Language.En.ToString().ToLower()
                    ? predicate.And(b =>
                        b.NameEn.ToLower().Contains(filter.Name.ToLower()) ||
                        b.NameEn.ToLower() == filter.Name.ToLower())
                    : predicate.And(b =>
                        b.NameAr.ToLower().Contains(filter.Name.ToLower()) ||
                        b.NameAr.ToLower() == filter.Name.ToLower());
            if (filter?.IsDeleted != null) predicate = predicate.And(b => b.IsDeleted == filter.IsDeleted);

            return predicate;
        }

        private async Task<ICollection<ServiceDto>> CheckFavoriteService(ICollection<ServiceDto> dtos)
        {
            var userFavoriteServices = await UnitOfWork.GetEntityRepository<Entities.Entities.UserFavoriteService>()
                .FindAllAsync(x => x.UserId == ClaimData.Email && x.IsFavorite);
            var ids = userFavoriteServices.Select(x => x.ServiceId).ToList();
            dtos.ForEach(e =>
            {
                if (e.Id != null && ids.Contains(e.Id.Value)) e.IsFavorite = true;
            });
            return dtos;
        }
    }
}