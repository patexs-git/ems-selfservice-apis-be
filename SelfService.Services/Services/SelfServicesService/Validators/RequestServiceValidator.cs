using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using LinqKit;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SelfService.Entities.Entities;
using SelfService.Services.Services.Base;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.SelfServicesService.Validators
{
    public class RequestServiceValidator : Validator<Service> , IRequestServiceValidator
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        public RequestServiceValidator(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }
        public override async Task<(bool, string)> Validate(Service entity)
        {
            if (!entity.AllowConcurrentRequests)
            {
                var userCurrentRequests = await _unitOfWork.GetRepositoryInstance<Request>()
                    .FindAllAsync(PredicateBuilderFunction(entity.Id));
                if (userCurrentRequests.Any())
                {
                    return (false, "ERR_INT_03");
                }
                
            }
            return (true, "");
        }

        private  Expression<Func<Request, bool>> PredicateBuilderFunction(Guid serviceId)
        {
            var claims = _httpContextAccessor.HttpContext.User;
            var email = claims?.FindFirst(t => t.Type == "user")?.Value + _configuration["MailDomainName"];
            var predicate = PredicateBuilder.New<Request>(true);
            predicate = predicate.And(x =>  x.CreatedForEmail == email && x.IsCompleted != true && x.ServiceId == serviceId);
            return predicate;
        }
    }
}
