using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Entities;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.LookupService.Dto;
using SelfService.Services.Services.TasksService.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.EntityFramework;


namespace SelfService.Services.Services.LookupService
{
    public class LookupService : ServiceResponse, ILookupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConsoleRepository _Repository;
        private readonly IRepository<ConsoleUserService> _GRepository;
        private readonly IRepository<EMSService> _emsServiceRepository;
        public LookupService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _Repository = _unitOfWork.GetRepository<IConsoleRepository>();
            _GRepository = _unitOfWork.GetRepository<IRepository<ConsoleUserService>>();
            _emsServiceRepository = _unitOfWork.GetRepository<IRepository<EMSService>>();
        }

        public async Task<ServiceOutput> GetAllServicesAsync()
        {
            var entities = await _unitOfWork.GetRepositoryInstance<Service>().GetAllAsync(a => a.ParentId == null && a.IsActive == true &&
                         (a.HasSubService == false || (a.HasSubService && a.SubServices.Any())) && a.HasPage == false);
            var data = _mapper.Map<IEnumerable<DropDownDto>>(entities);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetAllStatusesAsync()
        {
            var entities = await _unitOfWork.GetRepositoryInstance<RequestStatus>().GetAllAsync();
            var data = _mapper.Map<IEnumerable<DropDownDto>>(entities);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetAllPendingOnsAsync()
        {
            var entities = await _unitOfWork.GetRepositoryInstance<RequestPendingOn>().GetAllAsync();
            var data = _mapper.Map<IEnumerable<DropDownDto>>(entities);
            return GetResponse(data);
        }
        public async Task<ServiceOutput> GetAllActionsAsync()
        {
            var entities = await _unitOfWork.GetRepositoryInstance<SelfService.Entities.Entities.Action>().GetAllAsync();
            var data = _mapper.Map<IEnumerable<ActionDto>>(entities);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetConsoleServices(string userId)
        {
            var CUserServices = _GRepository.GetAll(s => s.UserId == userId).Select(s => s.ConsoleServiceGroupId).ToList();
            var result = (await _Repository.FindAllAsync(include: x =>
              x.Include(r => r.ConsoleRequests)
              .Include(gs => gs.ConsoleServiceGroups)
              .ThenInclude(g => g.ConsoleGroup)
              .Include(gs => gs.ConsoleServiceGroups).ThenInclude(g => g.ConsoleUserServices)
              ,
              predicate: x => x.ConsoleServiceGroups.Any(s => CUserServices.Contains(s.Id))
              //(s => s.ConsoleUserServices.Where( u => u.UserId == userId && s.Id == u.ConsoleServiceGroupId))


              )).ToList();

            var services = (from r in result
                            select new ConsoleServiceDto
                            {
                                Id = r.Id,
                                Name = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? r.NameEn : r.NameAr,

                                ConsoleGroupDtos = (from g in r.ConsoleServiceGroups
                                                    where CUserServices.Contains(g.Id)
                                                    select new ConsoleGroupDto
                                                    {
                                                        Code = g.ConsoleGroup.Code,
                                                        Name = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? g.ConsoleGroup.NameEn : g.ConsoleGroup.NameAr
                                                    }
                                                 ).ToList(),
                                ConsoleRequestDtos = (from rq in r.ConsoleRequests
                                                      select new ConsoleRequestDto
                                                      {
                                                          Code = rq.Code,
                                                          Name = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == Language.En.ToString().ToLower() ? rq.NameEn : rq.NameAr
                                                      }
                                                   ).ToList()
                            }
                     ).Distinct().ToList();
            // var services = ConsoleService.GetAll;
            // var data = _mapper.Map<IEnumerable<ConsoleServiceDto>>(services);
            return GetResponse(services);
        }


        /// <summary>
        /// Get Relatives Declaration from lookup
        /// maybe Relatives Declaration will get from integration
        /// if not get from integration, will get from LOV
        /// </summary>
        /// <returns></returns>
        public ServiceOutput GetRelativeRelationship()
        {
            var relativesRelationship = RelativeRelationship.GetAll;
            return GetResponse(relativesRelationship);
        }

        public async Task<ServiceOutput> GetEMSServices()
        {
            var emsServices = (await _emsServiceRepository.GetAllAsync(include:
                src => src.Include(s => s.EMSServiceGroups).ThenInclude(sg => sg.EMSGroup)))
                .Select(s => new GetEMSServiceDto
                {
                    Id = s.Id,
                    NameAr = s.NameAr,
                    NameEn = s.NameEn,
                    EMSGroups = new List<GetEMSGroup>(s.EMSServiceGroups.Select(sg => new GetEMSGroup
                    {
                        Id = sg.EMSGroup.Id,
                        NameAr = sg.EMSGroup.NameAr,
                        NameEn = sg.EMSGroup.NameEn,
                        Code = sg.EMSGroup.Code,
                    }))
                });

            return GetResponse(emsServices);
        }
    }
}
