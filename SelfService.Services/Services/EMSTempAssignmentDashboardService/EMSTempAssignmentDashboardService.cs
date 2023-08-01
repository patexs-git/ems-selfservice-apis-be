using Microsoft.WindowsAzure.Storage.Blob.Protocol;
using SelfService.Domain.Abstraction;
using SelfService.Services.Helpers.EMS.EMSReport;
using SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.EMSTempAssignmentService
{
    public class EMSTempAssignmentDashboardService : ServiceResponse, IEMSTempAssignmentDashboardService
    {
        private readonly IEMSTempAssignmentRequestsDashboardsRepository _emsTempAssignRepository;
        public EMSTempAssignmentDashboardService(IEMSTempAssignmentRequestsDashboardsRepository emsTempAssignRepository)
        {
            _emsTempAssignRepository = emsTempAssignRepository;
        }
        public async Task<ServiceOutput> GetRequestsBasedGrade(TempAssignmentDashboardRequest request)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
             (request.FromDate == null || x.CreatedDate >= request.FromDate)
             && (request.ToDate == null || x.CreatedDate <= request.ToDate));

            var result = requests.GroupBy(x => x.GradeEn)
                .Select(g => new TempAssignmentBasedGradeResponse
                {
                    CountOfReuqests = g.Count(),
                    GradeAR = g.FirstOrDefault().GradeAr,
                    GradeEN = g.FirstOrDefault().GradeEn,
                });
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetRequestsBasedJobTitle(TempAssignmentDashboardRequest request)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
             (request.FromDate == null || x.CreatedDate >= request.FromDate)
             && (request.ToDate == null || x.CreatedDate <= request.ToDate));

            var result = requests.GroupBy(x => x.JobTitle)
                .Select(g => new TempAssignmentBasedJobTitleResponse
                {
                    CountOfReuqests = g.Count(),
                    JobTitle = g.FirstOrDefault().JobTitle,
                });
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetRequestsBasedLocation(TempAssignmentDashboardRequest request)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
             (request.FromDate == null || x.CreatedDate >= request.FromDate)
             && (request.ToDate == null || x.CreatedDate <= request.ToDate));

            var result = requests.GroupBy(x => x.UpComingLocation)
                .Select(g => new TempAssignmentBasedLocationResponse
                {
                    CountOfReuqests = g.Count(),
                    Location = g.FirstOrDefault().UpComingLocation,
                });
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetRequestsBasedSector(TempAssignmentDashboardRequest request)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
             (request.FromDate == null || x.CreatedDate >= request.FromDate)
             && (request.ToDate == null || x.CreatedDate <= request.ToDate));

            var result = requests.GroupBy(x => x.SectorId)
                .Select(g => new TempAssignmentBasedSectorResponse
                {
                    CountOfReuqests = g.Count(),
                    SectorAR = g.FirstOrDefault().SectorAr,
                    SectorEN = g.FirstOrDefault().SectorEn,
                });
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetRequestsBasedStatus(TempAssignmentDashboardRequest request)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
             (request.FromDate == null || x.CreatedDate >= request.FromDate)
             && (request.ToDate == null || x.CreatedDate <= request.ToDate));

            var result = requests.GroupBy(x => x.statusId)
                .Select(g => new TempAssignmentBasedStatusResponse
                {
                    StatusId = g.Key,
                    StatusAR = g.FirstOrDefault().statusAr,
                    StatusEN = g.FirstOrDefault().statusEn,
                    CountOfReuqests = g.Count()
                });
            return GetResponse(result);
        }

        public async Task<ServiceOutput> GetRequestsBasedYears(TempAssignmentBasedYearsRequest request)
        {
            var requests = await _emsTempAssignRepository.FindAllAsync(x =>
             (request.fromYear == null || x.CreatedDate.Value.Year >= request.fromYear)
             && (request.toYear == null || x.CreatedDate.Value.Year <= request.toYear));

            var result = requests.GroupBy(x => x.CreatedDate.Value.Year)
                .Select(x => new TempAssignmentBasedYearsResponse
                {
                    Year = x.Key,
                    CountOfRqs = x.Count()
                });
            return GetResponse(result);
        }
    }
}
