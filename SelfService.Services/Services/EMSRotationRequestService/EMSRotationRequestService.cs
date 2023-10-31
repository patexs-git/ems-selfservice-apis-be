using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO.RotationRequest;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
using SelfService.Services.Services.EMSRotationRequestService.Dto;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MicroServicesUrls _microServicesUrls;
        private readonly string _userId;

        public EMSRotationRequestService(IUnitOfWork unitOfWork, IEMSRotationRequestRepository emsRotationRequestRepository, IEMSRotationCandidateRepository emsRotationCandidateRepository, IEMSRotationCandidateDestinationRepository emsRotationCandidateDestinationRepository,
            IEMSRepository emsRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor, MicroServicesUrls microServicesUrls)
        {
            _unitOfWork = unitOfWork;
            _emsRotationRequestRepository = emsRotationRequestRepository;
            _emsRotationCandidateRepository = emsRotationCandidateRepository;
            _emsRotationCandidateDestinationRepository = emsRotationCandidateDestinationRepository;
            _emsRepository = emsRepository;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _microServicesUrls = microServicesUrls;
            _userId = _httpContextAccessor.HttpContext.User.FindFirstValue("user");
        }

        public async Task<ServiceOutput> GetRotationRequestDetails(Guid requestId)
        {
            var rotationRequest = await _emsRotationRequestRepository.FirstOrDefaultAsync(x => x.RequestId == requestId);
            if (rotationRequest == null)
                throw new YouxelException("Error gathering rotation candidates information, please contact administrator!");

            if (rotationRequest.RotationStatusId == Entities.Enum.RotationStatus.UnderProcessing)
                throw new YouxelException(Language == Youxel.Dtos.Language.En ? "the request under processing" : "الطلب قيد المعالجة");

            var data = _mapper.Map<GetRotationRequestDetailsDto>(rotationRequest);
            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetAllRotationRequestCandidates(RotationCandidateFilterDto filter)
        {
            var (totalCount, rotationCandidates) = await _emsRotationCandidateRepository.GetAllRotationRequestCandidatesPaged(filter, _userId);

            if (!rotationCandidates.ToList().Any() || rotationCandidates == null)
                return GetResponse(null);
            var pagesCount = totalCount <= 10 ? 1 : totalCount / filter.Take;
            var data = _mapper.Map<List<GetRotationRequestCandidateDto>>(rotationCandidates);
            return GetPaginatedResponse(data, totalCount, pagesCount);
        }

        public async Task<ServiceOutput> GetHRFutureInfo(Guid rotationCandidateId)
        {
            var rotationCandidate = await _emsRotationCandidateRepository.FirstOrDefaultAsync(c => c.Id == rotationCandidateId,
                include: src => src.Include(c => c.EMSRotationCandidateDestination));
            if (rotationCandidate == null)
                throw new YouxelException("Rotation Candidate Not Found!");

            var data = _mapper.Map<GetHRFutureInfoDto>(rotationCandidate);
            data.Image = _microServicesUrls.GetUserImageByMail + "/?userMail=" + rotationCandidate.Email;

            return GetResponse(data);
        }

        public async Task<ServiceOutput> EditHRFutureInfo(EditHRFutureInfoDto dto)
        {
            var rotationCandidate = await _emsRotationCandidateDestinationRepository.GetAsync(c => c.EMSRotationCandidateId == dto.Id);
            if (rotationCandidate == null)
                throw new YouxelException("Rotation Candidate Not Found!");

            var managerInfo = await _emsRepository.GetEmployeeInfoById(dto.FutureManagerId);
            var hrbpData = new HRFutureInfoDto
            {
                EmployeeId = rotationCandidate.EmployeeId,
                FutureManagerId = dto.FutureManagerId,
                FutureManagerAr = managerInfo.NameAr,
                FutureManagerEn = managerInfo.NameEn,
                LocationId = dto.LocationId,
                LocationAr = dto.LocationAr,
                LocationEn = dto.LocationEn,
                EffectiveDate = dto.EffectiveDate,
                ReasonOfChange = dto.ReasonOfChange,
            };

            rotationCandidate.HRBPData = hrbpData.ToJson();
            await _emsRotationCandidateDestinationRepository.UpdateAsync(rotationCandidate);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Updating HRBP Future Info");

            return GetResponse(true);
        }

        public async Task<ServiceOutput> UpdateCompensationDirectorSendBack(UpdateCompensationDirectorSendBackDto dto)
        {
            var rotationCandidate = await _emsRotationCandidateDestinationRepository.GetAsync(c => c.EMSRotationCandidateId == dto.Id);
            if (rotationCandidate == null)
                throw new YouxelException("Rotation Candidate Not Found!");

            rotationCandidate.DidCompensationDirectorSendBack = dto.IsSendBack;
            rotationCandidate.CompensationDirectorSendBackComment = !dto.IsSendBack ? null : dto.SendBackReason;
            await _emsRotationCandidateDestinationRepository.UpdateAsync(rotationCandidate);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Updating Compensation Director Send Back");

            return GetResponse(true);
        }

        public async Task<ServiceOutput> GetRotationCandidateDetatils(Guid rotationCandidateId)
        {
            var rotationCandidate = await _emsRotationCandidateRepository.FirstOrDefaultAsync(c => c.Id == rotationCandidateId,
                include: src => src.Include(c => c.EMSRotationCandidateDestination));
            if (rotationCandidate == null)
                throw new YouxelException("Rotation Candidate Not Found!");

            var data = _mapper.Map<GetRotationCandidateDetatilsDto>(rotationCandidate);
            data.Image = _microServicesUrls.GetUserImageByMail + "/?userMail=" + rotationCandidate.Email;

            return GetResponse(data);
        }

        public async Task<ServiceOutput> GetRotationCandidateCompensation(Guid rotationCandidateId)
        {
            try
            {
                var rotationCandidate = await _emsRotationCandidateRepository.FirstOrDefaultAsync(c => c.Id == rotationCandidateId,
                    include: src => src.Include(c => c.EMSRotationCandidateDestination));
                if (rotationCandidate == null)
                    throw new YouxelException("Rotation Candidate Not Found!");

                var data = _mapper.Map<GetRotationCandidateCompensationDto>(rotationCandidate);
                data.Image = _microServicesUrls.GetUserImageByMail + "/?userMail=" + rotationCandidate.Email;

                return GetResponse(data);
            }
            catch(Exception e)
            {
                throw new YouxelException("Error Found!");
            }
        }

        public async Task<ServiceOutput> UpdateRotationCandidateCompensation(UpdateRotationCandidateCompensationDto dto)
        {
            var rotationCandidate = await _emsRotationCandidateDestinationRepository.GetAsync(c => c.EMSRotationCandidateId == dto.Id, c => c.EMSRotationCandidate);
            if (rotationCandidate == null)
                throw new YouxelException("Rotation Candidate Not Found!");

            rotationCandidate.OldCompensationData = rotationCandidate.LastCompensationData ?? rotationCandidate.AutoCompensationData;
            rotationCandidate.LastCompensationData = dto.FutureEmployeeCompensation.ToJson();
            rotationCandidate.FutureTotalSalary = dto.FutureEmployeeCompensation.TotalSalary;
            rotationCandidate.HasFinancialImpact = rotationCandidate.EMSRotationCandidate.CurrentTotalSalary != dto.FutureEmployeeCompensation.TotalSalary;
            await _emsRotationCandidateDestinationRepository.UpdateAsync(rotationCandidate);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new YouxelException("Error Updating Compensation Data");

            return GetResponse(true);
        }
    }
}
