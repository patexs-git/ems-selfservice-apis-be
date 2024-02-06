using AutoMapper;
using Dapper;
using LinqKit;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MoreLinq;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.Service.ServiceAvailability;
using SelfService.Domain.Helpers;
using SelfService.Domain.IntegrationUrls;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.FormRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.RequestServices.Dto;
using SelfService.Services.Services.SelfServicesService.Dto;
using SelfService.Services.Services.SelfServicesService.Validators;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Validation.SelfService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.BusinessMessages;
using Youxel.Dtos;
using Youxel.EntityFramework;
using Youxel.Exceptions;
using Youxel.Pagination;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using StatusParent = SelfService.Entities.Enum.StatusParent;

namespace SelfService.Services.Services.SelfServicesService
{
    public class SelfServicesService : CrudService<Service, AddServiceDto, ServiceDto>, ISelfServicesService
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFormRepository _formRepository;
        private readonly string _language;
        private readonly MicroServicesUrls _urls;
        private readonly IIRequestRepository _requestRepository;
        private readonly IRequestStatusRepository _requestStatusRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IRequestServiceValidator _validator;
        private readonly ISelfServiceValidation _selfServiceValidation;
        private readonly IConfiguration _configuration;
        private readonly IUserCacheService _userCacheService;
        private readonly IBpmRepository _bpmRepository;
        private readonly ICommonServiceRepository _commonServiceRepository;

        public SelfServicesService(IServiceBaseParameter<Service, Guid?> parameters, IMapper mapper, IUnitOfWork uow,
            IFormRepository formRepository, MicroServicesUrls urls, IRequestServiceValidator validator, ISelfServiceValidation selfServiceValidation, IConfiguration configuration, IUserCacheService userCacheService, IBpmRepository bpmRepository, ICommonServiceRepository commonServiceRepository) : base(
            parameters)
        {
            _formRepository = formRepository;
            _urls = urls;
            _validator = validator;
            _selfServiceValidation = selfServiceValidation;
            _configuration = configuration;
            _userCacheService = userCacheService;
            _bpmRepository = bpmRepository;
            _commonServiceRepository = commonServiceRepository;
            _mapper = mapper;
            _uow = uow;
            _serviceRepository = _uow.GetRepository<IServiceRepository>();
            _requestRepository = _uow.GetRepository<IIRequestRepository>();
            _requestStatusRepository = _uow.GetRepository<IRequestStatusRepository>();
            _statusRepository = _uow.GetRepository<IStatusRepository>();
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

        }

        #region Public Methods

        /// <summary>
        /// Get By Category Id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="platform"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllByCategoryIdAsync(string userId, PlatformCode platform, Guid categoryId, string userEmail)
        {
            var userServices = await _uow.GetEntityRepository<Entities.Entities.UserFavoriteService>()
                .FindAllAsync(x => x.UserId == userId && x.IsFavorite);
            var services = (await _serviceRepository.FindAllAsync(include: x => x.Include(a => a.Category).Include(a => a.Category.Parent).Include(a => a.ParentService).Include(a => a.ParentService.ParentService),
                predicate: x => x.IsActive && x.CategoryId == categoryId
                , orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr))).ToList();

            var servicesIds = userServices.Select(x => x.ServiceId).ToList();
            EmployeeInfoDto userDetails = servicesIds.Any() ? await _userCacheService.RestoreUserFromCache(userEmail, Language.En) : null;

            var accessedServices = await _selfServiceValidation.ValidateServicesVisibility(userDetails, services);

            var data = _mapper.Map<List<Service>, List<ServiceDto>>(accessedServices);

            data.ForEach(e =>
            {
                e.IsFavorite = servicesIds.Contains((Guid)e.Id);
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
            });
            return GetResponse(data);



            //var result = accessedServices.Select(s => new ServiceListDto
            //{
            //    ServiceID = s.Id,
            //    ImageURL = s.ImageUrl,
            //    ImageUrlPng = s.ImageUrlPng,
            //    ServiceName = languageCode == Language.En ? s.NameEn : s.NameAr,
            //    ServiceNameEN = s.NameEn,
            //    ServiceNameAR = s.NameAr,
            //    CategoryName = s.Category.NameEn,
            //    description = languageCode == Language.En ? s.DescriptionEn : s.DescriptionAr,
            //    IsBookmarked = BookmarkedServices(userEmail, bookmarkIds, languageCode).Result.Contains(s.Id),
            //    HasSubService = s.HasSubService,
            //    BusinessName = s.BusinessServiceName,
            //    SubmittedFromMobile = s.SubmittedFromMobile
            //});

            //if (platform != PlatformCode.Web)
            //{
            //    var mobileServices = result.Where(x => x.SubmittedFromMobile).ToList();
            //    return mobileServices;
            //}
            //return result.ToList();
        }

        public async Task<ServiceOutput> GetVisibleServicesAsync(string userEmail)
        {
            var userDetails =
                await _userCacheService.RestoreUserFromCache(userEmail,
                    Language.En);
            var services = (await _serviceRepository.FindAllAsync(t => t.IsActive, include: queryable => queryable.Include(s => s.VisibilityManagements))).ToList();
            if (services == null)
            {
                return GetResponse(false);
            }
            services = await _selfServiceValidation.ValidateServicesVisibility(userDetails, services);
            return GetResponse(services);
        }

        public async Task<ServiceOutput> IsServiceVisibleAsync(Guid id, string userEmail)
        {
            var userDetails =
                await _userCacheService.RestoreUserFromCache(userEmail,
                    Language.En);
            var service = (await _serviceRepository.FirstOrDefaultAsync(t => t.Id==id && t.IsActive, include: queryable => queryable.Include(s => s.VisibilityManagements)));
            if (service == null)
            {
                return GetResponse(false);
            }
            var visibility = await _selfServiceValidation.ValidateServicesVisibility(userDetails, new []{service});
            return GetResponse(visibility.Any());
        }


        public async Task<ServiceOutput> GetAllByCategoryIdInAdminAsync(string userId, PlatformCode platform, Guid categoryId)
        {

            var services = (await _serviceRepository.FindAllAsync(include:
                    x => x.Include(a => a.Category)
                    .Include(a => a.Category.Parent)
                    .Include(a => a.ParentService)
                    .Include(a => a.ParentService.ParentService),
                predicate: x => x.CategoryId == categoryId
                , orderBy:
                x => _language == Language.En.ToString()
                    ? x.OrderBy(s => s.NameEn)
                    : x.OrderBy(s => s.NameAr)))
                .ToList();



            var data = _mapper.Map<List<Service>, List<ServiceDto>>(services);

            data.ForEach(e =>
            {
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
            });
            return GetResponse(data);



            //var result = accessedServices.Select(s => new ServiceListDto
            //{
            //    ServiceID = s.Id,
            //    ImageURL = s.ImageUrl,
            //    ImageUrlPng = s.ImageUrlPng,
            //    ServiceName = languageCode == Language.En ? s.NameEn : s.NameAr,
            //    ServiceNameEN = s.NameEn,
            //    ServiceNameAR = s.NameAr,
            //    CategoryName = s.Category.NameEn,
            //    description = languageCode == Language.En ? s.DescriptionEn : s.DescriptionAr,
            //    IsBookmarked = BookmarkedServices(userEmail, bookmarkIds, languageCode).Result.Contains(s.Id),
            //    HasSubService = s.HasSubService,
            //    BusinessName = s.BusinessServiceName,
            //    SubmittedFromMobile = s.SubmittedFromMobile
            //});

            //if (platform != PlatformCode.Web)
            //{
            //    var mobileServices = result.Where(x => x.SubmittedFromMobile).ToList();
            //    return mobileServices;
            //}
            //return result.ToList();
        }

        /// <summary>
        /// Get Sub Services
        /// </summary>
        /// <param name="parentServiceId"></param>
        /// <param name="platform"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetSubServicesByServiceIdAsync(Guid parentServiceId, string userId,
            PlatformCode platform)
        {
            var service = await Repository.GetAsync(x => x.Id == parentServiceId);
            var parentService = Mapper.Map<Service, ParentServiceDto>(service);

            var entities = await Repository.FindAllAsync(x => x.ParentId == parentServiceId && x.IsActive, orderBy:
                x => x.OrderBy(s => s.Order), include: x => x.Include(s => s.VisibilityManagements)/* _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr)*/);

            var services = entities.ToList();

            if (!services.Any()) return GetResponse(null, "ERR_INT_10", false);
            EmployeeInfoDto userDetails =
                await _userCacheService.RestoreUserFromCache(userId + _configuration["MailDomainName"],
                    Language.En);

            var accessedServices = await _selfServiceValidation.ValidateServicesVisibility(userDetails, services);
            if (!accessedServices.Any()) return GetResponse(null, "ERR_INT_10", false);
            var data = Mapper.Map<IEnumerable<Service>, List<ServiceDto>>(accessedServices);

            data.ForEach(e =>
            {
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
            });
            var subServicesDto = new SubServicesDto()
            {
                SubServices = data,
                ParentService = parentService
            };
            return GetResponse(subServicesDto);
        }

        /// <summary>
        /// Get All SubServices (Active / Inactive) By ServiceIdAsync  For Admin
        /// </summary>
        /// <param name="parentServiceId"></param>
        /// <param name="platform"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllSubServicesByServiceIdAsync(Guid parentServiceId,
            PlatformCode platform)
        {
            var service = await Repository.GetAsync(x => x.Id == parentServiceId);
            var parentService = Mapper.Map<Service, ParentServiceDto>(service);

            var entities = await Repository.FindAllAsync(x => x.ParentId == parentServiceId, orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr));

            var services = entities.ToList();

            if (!services.Any()) return GetResponse(null, "ERR_INT_10", false);

            var data = Mapper.Map<IEnumerable<Service>, List<ServiceDto>>(services);

            data.ForEach(e =>
            {
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
            });
            var subServicesDto = new SubServicesDto()
            {
                SubServices = data,
                ParentService = parentService
            };
            return GetResponse(subServicesDto);
        }

        /// <summary>
        /// Get User Favorite Services
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetUserFavoriteServicesAsync(string userId, string userEmail)
        {
            var userDetails =
                await _userCacheService.RestoreUserFromCache(userEmail,
                    Language.En);
            var userServices = (await _uow.GetEntityRepository<Entities.Entities.UserFavoriteService>()
                .FindAllAsync(x => x.UserId == userId && x.IsFavorite)).ToList();

            var servicesIds = userServices.Select(x => x.ServiceId).ToList();

            var favoriteServices = (await _serviceRepository.FindAllAsync(x => servicesIds.Contains(x.Id), orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr), include: src => src.Include(v => v.VisibilityManagements))).ToList();

            var accessedServices = await _selfServiceValidation.ValidateServicesVisibility(userDetails, favoriteServices);
            if (!accessedServices.Any()) return GetResponse(null);
            var data = Mapper.Map<IEnumerable<Service>, List<ServiceDto>>(accessedServices);


            data.ForEach(e =>
            {
                e.FavoriteDate = userServices.FirstOrDefault(x => x.ServiceId == e.Id)?.ModifiedDate;
                e.IsFavorite = true;
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
            });

            return GetResponse(data);
        }
        /// <summary>
        /// Get User Common Services
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        #region Don't Delete 
        //public async Task<ServiceOutput> GetCommonServicesAsync(string userId)
        //{
        //    var requests = _requestRepository.GetAll();
        //    var list = requests.GroupBy(e => e.ServiceId).Select(e => new
        //    {
        //        serviceId = e.Key,
        //        Count = e.Count()
        //    }).OrderByDescending(e => e.Count).ToList();


        //    var userDetails =
        //        await _userCacheService.RestoreUserFromCache(ClaimData.Email + _configuration["MailDomainName"],
        //            Language.En);
        //    var userServices = (await _uow.GetEntityRepository<Entities.Entities.UserFavoriteService>()
        //        .FindAllAsync(x => x.UserId == userId && x.IsFavorite)).ToList();

        //    var servicesIds = list.Select(x => x.serviceId).ToList();

        //    var favoriteServices = (await _serviceRepository.FindAllAsync(x => servicesIds.Contains(x.Id), orderBy:
        //        x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr), include: src => src.Include(v => v.VisibilityManagements))).ToList();

        //    var accessedServices = await _selfServiceValidation.ValidateServicesVisibility(userDetails, favoriteServices);
        //    if (!accessedServices.Any()) return GetResponse(null);
        //    var data = Mapper.Map<IEnumerable<Service>, List<ServiceDto>>(accessedServices);


        //    data.ForEach(e =>
        //    {
        //        e.FavoriteDate = userServices.FirstOrDefault(x => x.ServiceId == e.Id)?.ModifiedDate;
        //        e.IsFavorite = userServices.FirstOrDefault(x => x.ServiceId == e.Id) != null ? true : false;
        //        e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
        //        e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
        //        e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
        //    });

        //    return GetResponse(data.Take(6));
        //}
        #endregion
        public async Task<ServiceOutput> GetCommonServicesAsync()
        {
            var commonServices = await _commonServiceRepository.GetAllAsync();
            var data = _mapper.Map<List<CommonServiceDto>>(commonServices);
            data.ForEach(e => e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl);
            return GetResponse(data);
        }
        /// <summary>
        /// Validate Service
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> ValidateService(Guid id, PlatformCode Platform)
        {
            var entity = await Repository.GetAsync(x => x.Id == id);
            if (entity != null)
            {

                var result = await _validator.Validate(entity);
                if (result.Item1)
                {
                    return GetResponse(true);
                }

                if (Platform == PlatformCode.Android || Platform == PlatformCode.Ios)
                {
                    return GetResponse(null, result.Item2, false);
                }

                var dto = new
                {
                    Message = SystemMessages.GetErrorMessage(result.Item2),
                    Data = false
                };

                return GetResponse(dto);



            }

            throw new EntityNotFoundException(id.ToString());
        }

        /// <summary>
        /// Get All Services
        /// </summary>
        /// <param name="platform"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetAllAsync(PlatformCode platform)
        {
            var userFavorites = await UnitOfWork.GetEntityRepository<Entities.Entities.UserFavoriteService>()
                .FindAllAsync(x => x.UserId == ClaimData.Email && x.IsFavorite);
            var ids = userFavorites.Select(x => x.ServiceId).ToList();
            var services = await _serviceRepository.FindAllAsync(x => x.IsActive &&
                                                                       (x.HasSubService == false || (x.HasSubService && x.SubServices.Any())),
                include: x => x.Include(a => a.Category).Include(a => a.Category.Parent), orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr));
            var data = _mapper.Map<List<Service>, List<ServiceDto>>(services.ToList());
            data.ForEach(e =>
            {
                if (ids.Contains(e.Id.Value))
                {
                    e.IsFavorite = true;
                }

                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;

            });
            return GetResponse(data);
        }

        /// <summary>
        /// Get All Parent Services For Admin
        /// </summary>
        /// <param name="platform"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetParentServicesForAdmin(PlatformCode platform)
        {
            var services = await _serviceRepository.FindAllAsync(x => x.HasSubService,
                include: x => x.Include(a => a.Category).Include(a => a.Category.Parent), orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr));
            var data = _mapper.Map<List<Service>, List<ServiceDto>>(services.ToList());
            data.ForEach(e =>
            {
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;

            });
            return GetResponse(data);
        }

        /// <summary>
        /// Get All Paged
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>


        public async Task<ServiceOutput> GetAllPagedAsync(BaseParam<ServiceFilter> filter)
        {
            var limit = filter.PageSize;
            var offset = --filter.PageNumber * filter.PageSize;
            var query = await _serviceRepository.FindPagedAsync(PredicateBuilderFunction(filter.Filter), offset, limit,
                filter.OrderByValue, x => x.Include(a => a.Category).Include(a => a.Category.Parent).Include(a => a.ParentService).Include(a => a.ParentService.ParentService));
            var data = _mapper.Map<IEnumerable<Service>, IEnumerable<ServiceDto>>(query.Item2);
            data.ForEach(e =>
            {
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
            });
            return GetPaginatedResponse(data, query.Item1, Convert.ToInt32(Math.Ceiling((double)query.Item1 / limit)));
        }

        /// <summary>
        /// Get Service From
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="serviceId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetServiceForm(string userEmail, Guid serviceId, bool isEditMode)
        {
            var service = await Repository.FirstOrDefaultAsync(x => x.Id == serviceId,
             include: x => x.Include(a=>a.VisibilityManagements).Include(a => a.Category).ThenInclude(a => a.Parent));
            if (service == null)
            {
                throw new EntityNotFoundException(serviceId.ToString());
            }
            if (!service.IsActive)
            {
                if (!isEditMode || !service.IsEditActive)
                    return GetResponse(null, "ERR_Internal_21", false);
            }
            if (service.FormCode == null)
            {
                return GetResponse(null, "ERR_Internal_22", false);
            }
            var userDetails =
               await _userCacheService.RestoreUserFromCache(userEmail,
                   Language.En);
            
            var visibility = await _selfServiceValidation.ValidateServicesVisibility(userDetails, new[] { service });
            if (!visibility.Any())
                return GetResponse(null, "ERR_Internal_028", false);

            //Warning : Don't Removing these commented lines
            //var validatedService = await _selfServiceValidation.ValidateServicesVisibility(userEmail, languageCode, service);

            //if (validatedService.Count <= 0)
            //{
            //   throw new BusinessException("ERR_Internal_027");
            //}



            var form = await _formRepository.GetForm(service.FormCode);

            var serviceDto = new GetServiceFormOutput
            {
                RequestForm = form,
                ServiceName = _language == "en" ? service.NameEn : service.NameAr,
                ServiceCode = service.ServiceCode,
                ServiceNameEn = service.NameEn,
                ServiceNameAr = service.NameAr,
                ParentCategoryNameEn = service?.Category?.Parent?.NameEn,
                ParentCategoryNameAr = service?.Category?.Parent?.NameAr,
                CategoryNameEn = service?.Category?.NameEn,
                CategoryNameAr = service?.Category?.NameAr,
                serviceRequestPrefix = service?.ServiceRequestPrefix
            };
            //TODO confirm deletion of eligibility from hossam
            //var result = await CheckEligibility(userEmail, serviceId, userData);

            // TODO GetTheForm Form the formBuilder

            return GetResponse(serviceDto);
        }

        /// <summary>
        /// Get Service Additional From
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="serviceId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetServiceAdditionalForm(string userEmail, Guid serviceId)
        {
            var service = await _serviceRepository.GetAsync(x => x.Id == serviceId);
            if (service == null)
            {
                throw new EntityNotFoundException(serviceId.ToString());
            }

            if (!service.IsActive && !service.IsEditActive)
                return GetResponse(null, "ERR_Internal_21", false);


            //Warning : Don't Removing these commented lines
            //var validatedService = await _selfServiceValidation.ValidateServicesVisibility(userEmail, languageCode, service);

            //if (validatedService.Count <= 0)
            //{
            //   throw new BusinessException("ERR_Internal_027");
            //}

            if (service.AdditionalFormCode == null)
            {
                return GetResponse(null, "ERR_Internal_22", false);
            }

            var form = await _formRepository.GetForm(service.AdditionalFormCode);

            var serviceDto = new GetServiceFormOutput
            { RequestForm = form, ServiceName = _language == "en" ? service.NameEn : service.NameAr, ServiceCode = service.ServiceCode };
            //TODO confirm deletion of eligibility from hossam
            //var result = await CheckEligibility(userEmail, serviceId, userData);

            // TODO GetTheForm Form the formBuilder

            return GetResponse(serviceDto);
        }

        /// <summary>
        /// Get Service Details
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public override async Task<ServiceOutput> GetByIdAsync(Guid id)
        {
            var query = await Repository.FirstOrDefaultAsync(x => x.Id == id,
                include: x => x.Include(a => a.Category).Include(a => a.Category.Parent).Include(a => a.ParentService).Include(a => a.ParentService.ParentService));
            var data = Mapper.Map<Service, AdminServiceDto>(query);
            data.ImageUrl = _urls.GetAttachmentById + "/" + data.ImageUrl;
            data.ImageUrlPng = _urls.GetAttachmentById + "/" + data.ImageUrlPng;
            data.ActiveImageUrl = _urls.GetAttachmentById + "/" + data.ActiveImageUrl;
            //data.ServiceRequestStatuses = await GetServiceRequestStatuses(id);
            return GetResponse(data);
        }



        /// <summary>
        /// Search Services
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="paginationObject"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> Search(string keyword, PaginationObject paginationObject, string platform, string userEmail)
        {

            var favoriteServices = (await UnitOfWork.GetEntityRepository<Entities.Entities.UserFavoriteService>()
                .FindAllAsync(x => x.UserId == ClaimData.Email && x.IsFavorite)).ToList();
            var servicesIds = favoriteServices.Select(x => x.ServiceId).ToList();
            if (string.IsNullOrEmpty(keyword))
            {
                keyword = "";
            }

            int limit = paginationObject.PageSize;
            int offset = ((--paginationObject.PageNumber) * paginationObject.PageSize);

            (int, IEnumerable<Service>) query;

            if (!string.IsNullOrEmpty(platform) & (platform == "Android" || platform == "ios"))  // this for mobile calls (ignore services not visible in mobile )
            {
                query = await _serviceRepository.FindPagedAsync(
               a => (a.NameAr.ToLower().Contains(keyword.ToLower()) || a.NameEn.ToLower().Contains(keyword.ToLower()) || a.DisplayNameAr.ToLower().Contains(keyword.ToLower()) || a.DisplayNameEn.ToLower().Contains(keyword.ToLower()))
                     && (a.IsListed == true && a.IsActive == true && a.IsMobileView == true), skip: offset, take: limit, null, include: queryable => queryable.Include(s => s.VisibilityManagements));

            }
            else    //this for Web Calls
            {
                query = await _serviceRepository.FindPagedAsync(
                a => (a.NameAr.ToLower().Contains(keyword.ToLower()) || a.NameEn.ToLower().Contains(keyword.ToLower()) || a.DisplayNameAr.ToLower().Contains(keyword.ToLower()) || a.DisplayNameEn.ToLower().Contains(keyword.ToLower()))
                     && a.IsListed == true && a.IsActive == true, skip: offset, take: limit, null, include: queryable => queryable.Include(s => s.VisibilityManagements));

            }
            EmployeeInfoDto userDetails = servicesIds.Any() ? await _userCacheService.RestoreUserFromCache(userEmail, Language.En) : null;
            var services = await _selfServiceValidation.ValidateServicesVisibility(userDetails, query.Item2);
            var data = _mapper.Map<List<Service>, List<ServiceDto>>(services);
            data.ForEach(e =>
            {
                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
                e.IsFavorite = servicesIds.Contains(e.Id.Value);
            });

            double count = Convert.ToDouble(query.Item1);
            return GetPaginatedResponse(data.OrderBy(a => a.Name), data.Count(),
                Convert.ToInt32(Math.Ceiling(count / limit)));
        }

        /// <summary>
        /// Get Service Statstics
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetServiceStatistics(ServiceStatisticsDto dto)
        {
            var requests = (await _requestRepository.FindAllSelectAsync(x => new Request
            {
                Id = x.Id,
                ServiceId = x.ServiceId,
                Status = x.Status,
                StatusId = x.StatusId,
                ModifiedDate = x.ModifiedDate,
                CreatedDate = x.CreatedDate
            }, StatisticsPredicateBuilder(dto))).ToList();
            var approvedStatus = await _statusRepository.GetAsync(x => x.Id == (long)StatusParent.Approved);
            var pendingStatus = await _statusRepository.GetAsync(x => x.Id == (long)StatusParent.Pending);
            var rejectedStatus = await _statusRepository.GetAsync(x => x.Id == (long)StatusParent.Rejected);
            var approvedRequests = new StatusObjectDto
            {
                Name = _language == Language.En.ToString().ToLower() ? approvedStatus.NameEn : approvedStatus.NameAr,
                StatusColor = approvedStatus.StatusColor
            };
            var pendingRequests = new StatusObjectDto
            {
                Name = _language == Language.En.ToString().ToLower() ? pendingStatus.NameEn : pendingStatus.NameAr,
                StatusColor = pendingStatus.StatusColor
            };
            var rejectedRequests = new StatusObjectDto
            {
                Name = _language == Language.En.ToString().ToLower() ? rejectedStatus.NameEn : rejectedStatus.NameAr,
                StatusColor = rejectedStatus.StatusColor
            };

            GetApprovedRequests(approvedRequests, requests);
            GetPendingRequests(pendingRequests, requests);
            GetRejectedRequests(rejectedRequests, requests);
            var result = new List<StatusObjectDto> { approvedRequests, pendingRequests, rejectedRequests };
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetServiceWithRequestsCount(ServicesWithRequestCountFilterDto filter, string sortOrder)
        {
            var servicesList = new List<List<ServicesWithRequestCountDto>>();
            var services = (await _serviceRepository.FindAllSelectAsync(x => new ServicesWithRequestCountDto
            {
                Name = _language == "en" ? x.NameEn : x.NameAr,
                Count =
                      (filter.From == null && filter.To != null) ? x.Requests.Count(e => e.CreatedDate.Date <= filter.To.Value.Date) :
                      (filter.To == null && filter.From != null) ? x.Requests.Count(e => e.CreatedDate.Date >= filter.From.Value.Date) :
                      (filter.From != null && filter.To != null) ?
                      x.Requests.Count(e => e.CreatedDate.Date >= filter.From.Value.Date && e.CreatedDate.Date <= filter.To.Value.Date) :
                      x.Requests.Count()
            }, x => !x.HasSubService));
            if (string.IsNullOrEmpty(sortOrder))
            {
                sortOrder = "";
            }

            services = sortOrder.ToLower() switch
            {
                "count" => services.OrderBy(x => x.Count),
                _ => services.OrderByDescending(x => x.Count)
            };

            servicesList.Add(services.ToList());

            var language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;

            var requestsExcelSheet = ExcelGeneratorEngine.CreateExcel(servicesList, language);
            var sheet = requestsExcelSheet.ToArray();
            var sheetBase64 = Convert.ToBase64String(sheet);

            return GetResponse(sheetBase64);
        }

        public async Task<ServiceOutput> GetServiceWithRequestsCountPaged(ServicesWithRequestCountFilterDto filter,
            int pageSize, int pageNum, string sortOrder)
        {
            var limit = pageSize;
            var offset = --pageNum * pageSize;


            var services = (await _serviceRepository.FindAllSelectAsync(x => new ServicesWithRequestsDto
            {
                Id = x.Id,
                Name = _language == "en" ? x.NameEn : x.NameAr,
                Count =
                    (filter.From == null && filter.To != null) ? x.Requests.Count(e => e.CreatedDate.Date <= filter.To.Value.Date) :
                        (filter.To == null && filter.From != null) ? x.Requests.Count(e => e.CreatedDate.Date >= filter.From.Value.Date) :
                            (filter.From != null && filter.To != null) ?
                                x.Requests.Count(e => e.CreatedDate.Date >= filter.From.Value.Date && e.CreatedDate.Date <= filter.To.Value.Date) :
                                x.Requests.Count()
            }, x => !x.HasSubService));

            if (string.IsNullOrEmpty(sortOrder))
            {
                sortOrder = "";
            }

            services = sortOrder.ToLower() switch
            {
                "count" => services.OrderBy(x => x.Count),
                _ => services.OrderByDescending(x => x.Count)
            };

            var totalCount = services.Count();

            services = services.Skip(offset).Take(limit);


            return GetPaginatedResponse(services, totalCount, Convert.ToInt32(Math.Ceiling((double)totalCount / limit)));
        }

        public async Task<ServiceOutput> ChangeServiceStatusAsync(ChangeStatusDto model)
        {
            var service = await Repository.FirstOrDefaultAsync(x => x.Id == model.Id,
                include: x => x.Include(a => a.SubServices));

            if (service.HasSubService)
            {
                if (!service.SubServices.Any() && model.IsActive)
                {
                    return GetResponse(null, "ERR_INT_11", false);
                }
                else
                {
                    service.IsActive = model.IsActive;
                    foreach (var item in service.SubServices)
                    {
                        item.IsActive = model.IsActive;
                        item.ModifiedDate = DateTime.Now;                       
                    }
                    await Repository.UpdateAsync(service);
                    var affectedRows = await _uow.CommitAsync();
                    if (affectedRows > 0) return GetResponse(true);
                }
            }
            else
            {
                service.ModifiedDate = DateTime.Now;
                service.IsActive = model.IsActive;
                await Repository.UpdateAsync(service);
                var affectedRows = await _uow.CommitAsync();
                if (affectedRows > 0) return GetResponse(true);
            }

            return GetResponse(true);
        }

        public async Task<ServiceOutput> ServiceSearch(string keyword, string userEmail)
        {
            var userFavorites = await UnitOfWork.GetEntityRepository<Entities.Entities.UserFavoriteService>()
               .FindAllAsync(x => x.UserId == ClaimData.Email && x.IsFavorite);
            var ids = userFavorites.Select(x => x.ServiceId).ToList();
            IEnumerable<Service> services = new List<Service>();
            if (String.IsNullOrEmpty(keyword))
            {
                services = await _serviceRepository.FindAllAsync(x =>
                x.IsActive && x.ParentId == null &&
                (x.HasSubService == false || (x.HasSubService && x.SubServices.Any())),
                include: x => x.Include(a => a.Category).Include(a => a.Category.Parent).Include(y => y.VisibilityManagements), orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr));
            }
            else
            {
                services = await _serviceRepository.FindAllAsync(x =>
           (x.NameEn.ToLower().Contains(keyword.ToLower()) || x.NameAr.ToLower().Contains(keyword.ToLower()))
             //_language == Language.En.ToString() ? x.NameEn.ToLower().Contains(keyword.ToLower()) : x.NameAr.ToLower().Contains(keyword.ToLower())
             && x.IsActive && x.ParentId == null &&
             (x.HasSubService == false || (x.HasSubService && x.SubServices.Any())),
                include: x => x.Include(a => a.Category).Include(a => a.Category.Parent).Include(v => v.VisibilityManagements), orderBy:
                x => _language == Language.En.ToString() ? x.OrderBy(s => s.NameEn) : x.OrderBy(s => s.NameAr));
            }
            EmployeeInfoDto userDetails = await _userCacheService.RestoreUserFromCache(userEmail, Language.En);
            services = await _selfServiceValidation.ValidateServicesVisibility(userDetails, services);
            var data = _mapper.Map<List<Service>, List<ServiceDto>>(services.ToList());
            data.ForEach(e =>
            {
                if (ids.Contains(e.Id.Value))
                {
                    e.IsFavorite = true;
                }



                e.ImageUrl = _urls.GetAttachmentById + "/" + e.ImageUrl;
                e.ActiveImageUrl = _urls.GetAttachmentById + "/" + e.ActiveImageUrl;
                e.ImageUrlPng = _urls.GetAttachmentById + "/" + e.ImageUrlPng;



            });
            return GetResponse(data);
        }

        /// <summary>
        /// Search Services
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> GetRoleMembers(string roleName)
        {
            var response = await _bpmRepository.GetRoleMembers(roleName);
            if (response == null)
                return GetResponse(null, "ERR_Internal_20", false);
            return GetResponse(new { RoleMembers = response.RoleMembers });
        }

        /// <summary>
        /// check Services availability
        /// </summary>
        /// <param name="serviceId"></param>
        /// <returns></returns>
        public async Task<ServiceOutput> CheckServiceAvailabilityAsync(Guid serviceId)
        {
            var connectionString = _configuration["ConnectionStrings:SelfServiceDatabase"];
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string commentsQuery = @"SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
                                         select * from ServiceAvailability WHERE ServiceId=@serviceId;
                                         SET TRANSACTION ISOLATION LEVEL READ COMMITTED";
                var serviceAvailabillity = await connection.QueryFirstOrDefaultAsync<ServiceAvailability>(commentsQuery, new { serviceId = serviceId });
                await connection.CloseAsync();

                if (serviceAvailabillity == null)
                    return GetResponse(new ServiceAvailabilityResponseDto() { Available = true });

                if (DateTime.UtcNow.AddHours(3).Date >= serviceAvailabillity.From.Date && DateTime.UtcNow.AddHours(3).Date <= serviceAvailabillity.To.Date)
                    return GetResponse(new ServiceAvailabilityResponseDto()
                    {
                        Available = false,
                        Image = _urls.GetAttachmentById + "/" + serviceAvailabillity.Image,
                        Message = _language == "en" ? serviceAvailabillity.MessageEn : serviceAvailabillity.MessageAr
                    });
            }
            return GetResponse(new ServiceAvailabilityResponseDto() { Available = true });
        }

        #endregion



        #region Private Methods

        Expression<Func<Service, bool>> PredicateBuilderFunction(ServiceFilter filter)
        {
            var predicate = PredicateBuilder.New<Service>(true);

            if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
            {
                predicate = predicate.And(b => b.Id == filter.ServiceId);
            }

            if (filter?.SubCategoryId != Guid.Empty && filter?.SubCategoryId != null)
            {
                predicate = predicate.And(b => b.CategoryId == filter.SubCategoryId);
            }

            if (filter?.CategoryId != Guid.Empty && filter?.CategoryId != null)
            {
                predicate = predicate.And(b => b.Category.ParentId == filter.CategoryId);
            }


            if (filter?.IsActive != null)
            {
                predicate = predicate.And(b => b.IsActive == filter.IsActive);
            }
            if (filter?.HasSubService != null)
            {
                predicate = predicate.And(b => b.HasSubService == filter.HasSubService);
            }
            if (!string.IsNullOrWhiteSpace(filter?.ServiceName))
            {
                predicate = _language == Language.En.ToString().ToLower()
                    ? predicate.And(b =>
                        b.NameEn.ToLower().Contains(filter.ServiceName.ToLower()) ||
                        b.NameEn.ToLower() == filter.ServiceName.ToLower())
                    : predicate.And(b =>
                        b.NameAr.ToLower().Contains(filter.ServiceName.ToLower()) ||
                        b.NameAr.ToLower() == filter.ServiceName.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(filter?.ServiceCode))
            {
                predicate = predicate.And(b =>
                        b.ServiceCode.ToLower().Contains(filter.ServiceCode.ToLower()) ||
                        b.ServiceCode.ToLower() == filter.ServiceCode.ToLower());
            }
            if (!string.IsNullOrWhiteSpace(filter?.DisplayServiceName))
            {
                predicate = _language == Language.En.ToString().ToLower()
                    ? predicate.And(b =>
                        b.DisplayNameEn.ToLower().Contains(filter.DisplayServiceName.ToLower()) ||
                        b.DisplayNameEn.ToLower() == filter.DisplayServiceName.ToLower())
                    : predicate.And(b =>
                        b.DisplayNameAr.ToLower().Contains(filter.DisplayServiceName.ToLower()) ||
                        b.DisplayNameAr.ToLower() == filter.DisplayServiceName.ToLower());
            }


            return predicate;
        }

        Expression<Func<Request, bool>> StatisticsPredicateBuilder(ServiceStatisticsDto filter)
        {
            var predicate = PredicateBuilder.New<Request>(true);

            if (filter?.ServiceId != Guid.Empty && filter?.ServiceId != null)
            {
                predicate = predicate.And(b => b.ServiceId == filter.ServiceId);
            }

            if (filter?.From != null)
            {
                predicate = predicate.And(e => e.CreatedDate.Date >= filter.From.Value.Date);
            }

            if (filter?.To != null)
            {
                predicate = predicate.And(e => e.CreatedDate.Date <= filter.To.Value.Date);
            }

            if (!string.IsNullOrEmpty(filter?.GrievanceType))
            {
                predicate = predicate.And(e => e.SubmittedRowDataJson.Contains("\"key\":\"" + filter.GrievanceType + "\""));
            }

            return predicate;
        }

        private async Task<IEnumerable<ServiceRequestStatusDto>> GetServiceRequestStatuses(Guid serviceId)
        {
            var statuses = await _requestStatusRepository.GetAllAsync();
            var statusCounts = await _requestRepository.Query()
                .Where(t => t.ServiceId == serviceId).GroupBy(t => t.StatusId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();
            var totalCount = statusCounts.Sum(t => t.Count);

            //Prevents exception if total count = 0 => if number / 0
            totalCount = totalCount > 0 ? totalCount : 1;

            return statuses.Select(t =>
            {
                var statusCount = statusCounts.FirstOrDefault(c => c.Key == t.Id);
                var count = statusCount?.Count ?? 0;
                var percentage = 100 * (float)count / totalCount;
                return new ServiceRequestStatusDto
                { RequestStatus = _mapper.Map<RequestStatusDto>(t), Count = count, Percentage = percentage };
            });
        }

        private void GetApprovedRequests(StatusObjectDto approvedRequests, List<Request> requests)
        {
            var approved = requests.Where(x => x.Status.ParentId == (long)StatusParent.Approved).ToList();
            approvedRequests.TotalCount = approved.Count();
            var grouped = approved.GroupBy(x => x.StatusId);
            foreach (var request in grouped)
            {
                var statusBreakdown = new StatusBreakDownDto
                {
                    Count = approved.Count(x => x.StatusId == request.Key),
                    Name = _language == Language.En.ToString().ToLower()
                        ? approved.FirstOrDefault(x => x.StatusId == request.Key)?.Status.NameEn
                        : request.FirstOrDefault(x => x.StatusId == request.Key)?.Status.NameAr,
                    StatusCode = request.FirstOrDefault(x => x.StatusId == request.Key)?.Status.StatusCode
                };
                approvedRequests.StatusBreakDown.Add(statusBreakdown);
            }
        }

        private void GetPendingRequests(StatusObjectDto pendingRequests, List<Request> requests)
        {
            var pending = requests.Where(x => x.Status.ParentId == (long)StatusParent.Pending).ToList();
            pendingRequests.TotalCount = pending.Count();
            var grouped = pending.GroupBy(x => x.StatusId);
            foreach (var request in grouped)
            {
                var statusBreakdown = new StatusBreakDownDto
                {
                    Count = pending.Count(x => x.StatusId == request.Key),
                    Name = _language == Language.En.ToString().ToLower()
                        ? pending.FirstOrDefault(x => x.StatusId == request.Key)?.Status.NameEn
                        : request.FirstOrDefault(x => x.StatusId == request.Key)?.Status.NameAr,
                    StatusCode = request.FirstOrDefault(x => x.StatusId == request.Key)?.Status.StatusCode
                };
                pendingRequests.StatusBreakDown.Add(statusBreakdown);
            }
        }

        private void GetRejectedRequests(StatusObjectDto rejectedRequests, List<Request> requests)
        {
            var rejected = requests.Where(x => x.Status.ParentId == (long)StatusParent.Rejected).ToList();
            rejectedRequests.TotalCount = rejected.Count();
            var grouped = rejected.GroupBy(x => x.StatusId);
            foreach (var request in grouped)
            {
                var statusBreakdown = new StatusBreakDownDto
                {
                    Count = rejected.Count(x => x.StatusId == request.Key),
                    Name = _language == Language.En.ToString().ToLower()
                        ? rejected.FirstOrDefault(x => x.StatusId == request.Key)?.Status.NameEn
                        : request.FirstOrDefault(x => x.StatusId == request.Key)?.Status.NameAr,
                    StatusCode = request.FirstOrDefault(x => x.StatusId == request.Key)?.Status.StatusCode
                };
                rejectedRequests.StatusBreakDown.Add(statusBreakdown);
            }
        }
        
        #endregion Private Methods
    }
}
