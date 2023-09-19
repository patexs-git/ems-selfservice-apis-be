using AutoMapper;
using SelfService.Domain.Abstraction;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using SelfService.Services.Services.InternalJobLiveDashboardService.JobAppsService.Dto;
using SelfService.Services.Services.JobApplication.Dto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.BaseServices;
using Youxel.BaseServices.Models;
using Youxel.EntityFramework;
using Youxel.Exceptions;

namespace SelfService.Services.Services.EMSRotationRequestService
{
    public class EMSRotationRequestService : ServiceResponse, IEMSRotationRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEMSRotationRequestRepository _emsRotationRequestRepository;
        private readonly IEMSRotationCandidateRepository _emsRotationCandidateRepository;
        private readonly IEMSRotationCandidateDestinationRepository _emsRotationCandidateDestinationRepository;
        private readonly IEMSRepository _emsRepository;
        private readonly IMapper _mapper;

        public EMSRotationRequestService(IUnitOfWork unitOfWork, IEMSRotationRequestRepository emsRotationRequestRepository, IEMSRotationCandidateRepository emsRotationCandidateRepository, IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository,
            IEMSRepository emsRepository, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _emsRotationRequestRepository = emsRotationRequestRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _emsRepository = emsRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOutput> GetRotationRequestDetails(Guid requestId)
        {
            var rotationRequest = await _emsRotationRequestRepository.FirstOrDefaultAsync(x => x.RequestId == requestId);
            if(rotationRequest == null)
                throw new YouxelException("Rotation Request Not Found!");

            var data = _mapper.Map<GetRotationRequestDetailsDto>(rotationRequest);
            return GetResponse(data);
        }

    }
}
