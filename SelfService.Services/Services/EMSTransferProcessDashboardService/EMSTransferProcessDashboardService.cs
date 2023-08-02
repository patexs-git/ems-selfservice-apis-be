using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using SelfService.Services.Helpers.EMS.EMSReport;
using SelfService.Services.Services.EMSMobIndexConfigService.DTO;
using SelfService.Services.Services.EMSTransferProcessDashboardService.DTO;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSTransferProcessDashboardService
{
    public class EMSTransferProcessDashboardService : ServiceResponse, IEMSTransferProcessDashboardService
    {
        private readonly IIRequestRepository _requestRepository;
        private readonly IEMSTransferProcessDashboardRepositoy _emsTransferProcessDashboardRepositoy;

        public EMSTransferProcessDashboardService(IIRequestRepository requestRepository, IEMSTransferProcessDashboardRepositoy emsTransferProcessDashboardRepositoy)
        {
            _requestRepository = requestRepository;
            _emsTransferProcessDashboardRepositoy = emsTransferProcessDashboardRepositoy;   
        }
        public async Task<ServiceOutput> GetRequestsBasedYears(TransferProcessBasedYearsRequest request)
        {
            var requests = await _requestRepository.FindAllAsync(x =>
              x.ServiceId.Equals(ServicesTypes.TransferProcess)
              && ((request.fromYear == null && x.CreatedDate.Year == DateTime.Now.Year) || (request.fromYear != null && x.CreatedDate.Year >= request.fromYear))
              && ((request.toYear == null && x.CreatedDate.Year == DateTime.Now.Year) || (request.toYear != null && x.CreatedDate.Year <= request.toYear)));

            var result = requests.GroupBy(x=>x.CreatedDate.Year).Select(x=>new TransferProcessBasedYearsResponse
            {
                Year = x.Key,
                CountOfRqs = x.Count()
            });
            return GetResponse(result);

        }
        public async Task<ServiceOutput> GetRequestsBasedStatus(TransferProcessDashboardRequest request)
        {
             
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x =>
                ((request.FromDate == null && x.CreatedDate >= ServicesTypes.DefaultDateTimeForTransferProcess) || (request.FromDate != null && x.CreatedDate >= request.FromDate))
                && ((request.ToDate == null && x.CreatedDate <= DateTime.Now) || (request.ToDate != null && x.CreatedDate <= request.ToDate)),
                include: src => src.Include(x => x.Status));

            var result = requests.GroupBy(x => x.StatusId)
                .Select(g => new TransferProcessBasedStatusResponse
                {
                    StatusId = g.Key,
                    StatusAR = g.FirstOrDefault().Status.NameAr,
                    StatusEN = g.FirstOrDefault().Status.NameEn,
                    CountOfReuqests = g.Count()
                });
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetRequestsBasedGrade(TransferProcessDashboardRequest request)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x=>
                ((request.FromDate == null && x.CreatedDate >= ServicesTypes.DefaultDateTimeForTransferProcess) || (request.FromDate != null && x.CreatedDate >= request.FromDate))
                && ((request.ToDate == null && x.CreatedDate <= DateTime.Now) || (request.ToDate != null && x.CreatedDate <= request.ToDate)));

            var result = requests.GroupBy(x => x.GradeEn)
                .Select(g => new TransferProcessBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().GradeAr,
                    GradeEN = g.FirstOrDefault().GradeEn,
                });
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetRequestsBasedSector(TransferProcessDashboardRequest request)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x =>
                ((request.FromDate == null && x.CreatedDate >= ServicesTypes.DefaultDateTimeForTransferProcess) || (request.FromDate != null && x.CreatedDate >= request.FromDate))
                && ((request.ToDate == null && x.CreatedDate <= DateTime.Now) || (request.ToDate != null && x.CreatedDate <= request.ToDate)));

            var result = requests.GroupBy(x => x.SectorId)
               .Select(g => new TransferProcessBasedSectorResponse
               {
                   CountOfReuqests = g.Count(),
                   SectorAR = g.FirstOrDefault().GradeAr,
                   SectorEN = g.FirstOrDefault().GradeEn,
               });
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetRequestsBasedPort(TransferProcessDashboardRequest request)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x =>
                ((request.FromDate == null && x.CreatedDate >= ServicesTypes.DefaultDateTimeForTransferProcess) || (request.FromDate != null && x.CreatedDate >= request.FromDate))
                && ((request.ToDate == null && x.CreatedDate <= DateTime.Now) || (request.ToDate != null && x.CreatedDate <= request.ToDate)));

            var SourceResult = requests
                .GroupBy(x => x.SourcePortEn).Select(s => new TransferProcessBasedPortResponse
                { 
                    PortId = s.Key,
                    SourceCountOfReuqests = s.Count() 
                });

            var DestinationResult = requests
                .GroupBy(x => x.DestinsionPortEn).Select(s => new TransferProcessBasedPortResponse
                {
                    PortId = s.Key,
                    DestinationCountOfReuqests = s.Count() 
                });

            var result = (SourceResult.Concat(DestinationResult))
                .GroupBy(s => s.PortId)
                .Select(s => new TransferProcessBasedPortResponse
                {
                    PortId = s.Key,
                    SourceCountOfReuqests = s.Where(a => a.SourceCountOfReuqests > 0)
                        .Select(a => a.SourceCountOfReuqests).FirstOrDefault(),
                    DestinationCountOfReuqests = s.Where(a => a.DestinationCountOfReuqests > 0)
                        .Select(a => a.DestinationCountOfReuqests).FirstOrDefault(),
                });

            return GetResponse(requests);
        }
        public async Task<ServiceOutput> GetRequestsBasedJobTitle(TransferProcessDashboardRequest request)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x =>
                ((request.FromDate == null && x.CreatedDate >= ServicesTypes.DefaultDateTimeForTransferProcess) || (request.FromDate != null && x.CreatedDate >= request.FromDate))
                && ((request.ToDate == null && x.CreatedDate <= DateTime.Now) || (request.ToDate != null && x.CreatedDate <= request.ToDate)));

            var result = requests.GroupBy(x => x.JobTitle)
                .Select(g => new TransferProcessBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitle = g.FirstOrDefault().JobTitle,
                });
            return GetResponse(result);
        }
        public async Task<ServiceOutput> GetRequestsBasedFinanicalImpact(TransferProcessDashboardRequest request)
        {
            var requests = await _emsTransferProcessDashboardRepositoy.FindAllAsync(x =>
                ((request.FromDate == null && x.CreatedDate >= ServicesTypes.DefaultDateTimeForTransferProcess) || (request.FromDate != null && x.CreatedDate >= request.FromDate))
                && ((request.ToDate == null && x.CreatedDate <= DateTime.Now) || (request.ToDate != null && x.CreatedDate <= request.ToDate)) 
                && x.FinanicalImpact != null);

            var result = requests.GroupBy(x => x.DestinsionPortEn)          // Future location
                 .Select(g => new TransferProcessBasedFinanicalImpactResponse
                 {
                     CountOfReuqestsTrue = g.Where(x => x.FinanicalImpact == true).Count(),
                     CountOfReuqestsFalse = g.Where(x => x.FinanicalImpact == false).Count(),
                     DestinationPortAR = g.FirstOrDefault().DestinsionPortAr,
                     DestinationPortEN = g.FirstNonDefault().DestinsionPortEn
                 });
            return GetResponse(result);
        }
    }
}
