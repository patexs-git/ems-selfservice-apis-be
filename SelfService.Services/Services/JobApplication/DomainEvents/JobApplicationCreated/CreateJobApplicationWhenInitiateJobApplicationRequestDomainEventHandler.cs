using AutoMapper;
using MediatR;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Domain.DTOS.JobApplication;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.JobApplication.DomainEvents.JobApplicationCreated
{
    public class CreateJobApplicationWhenInitiateJobApplicationRequestDomainEventHandler : INotificationHandler<JobApplicationCreatedDomainEvent>
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateJobApplicationWhenInitiateJobApplicationRequestDomainEventHandler(IJobApplicationRepository jobApplicationRepository, IEmployeeProfileRepository employeeProfileRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _employeeProfileRepository = employeeProfileRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async System.Threading.Tasks.Task Handle(JobApplicationCreatedDomainEvent notification, CancellationToken cancellationToken)
        {
            if (notification == null)
                return;
            var payload = JsonConvert.DeserializeObject<InitiateRequestDto[]>(notification.Request.SubmittedRowDataJson);
            var newPayload = payload.FirstOrDefault(r => r.name.ToString().Contains("new"));
            //var relativesDeclarations = newPayload.value[0]["relativesDeclarations"];
            //newPayload.value[0]["relativesDeclarations"] = relativesDeclarations.value;
            string attachments = JsonConvert.SerializeObject(newPayload.value[0]["attachments"].value);
            newPayload.value[0]["attachments"] = attachments;

            var employeeProfileId = (Guid)newPayload.value[0]["empInformation"].id;
            var employeeProfile = await _employeeProfileRepository.GetAsync(e => e.Id == employeeProfileId);
            AddJobApplicationDto addJobApplication = JsonConvert.DeserializeObject<AddJobApplicationDto>(newPayload.value[0].ToString());

            var jobApplication = _mapper.Map<Entities.Entities.JobApplication>(employeeProfile);
            jobApplication.EmployeeProfileId = employeeProfileId;
            jobApplication.RelativesDeclarations = _mapper.Map<List<Entities.Entities.RelativesDeclaration>>(addJobApplication.RelativesDeclarations);
            jobApplication.HasRelatives = addJobApplication.HasRelatives;
            jobApplication.LinkedInLink = addJobApplication.LinkedInLink;
            jobApplication.Attachments = addJobApplication.Attachments;

            jobApplication.Id = Guid.NewGuid();
            jobApplication.RequestId = notification.Request.Id;
            jobApplication.RequestOrder = notification.Request.RequestOrder;
            jobApplication.JobVacancyId = notification.JobVacancy.Id;
            jobApplication.JobVacancyRequestOrder = notification.JobVacancy.RequestOrder;
            jobApplication.RelativesDeclarations.ToList().ForEach(c => c.JobApplicationId = jobApplication.Id);
            jobApplication.LocationId = employeeProfile.LocationCode;
            jobApplication.SectorId = employeeProfile.SectorCode;
            jobApplication.JobCode = employeeProfile.PositionCode;
            jobApplication.JobTitleAr = employeeProfile.PositionNameAr;
            jobApplication.JobTitleEn = employeeProfile.PositionNameEn;

            jobApplication.CreatedByUserId = notification.Request.UserId;
            jobApplication.CreatedByNameEn = notification.Request.CreatedByNameEn;
            jobApplication.CreatedByNameAr = notification.Request.CreatedByNameAr;
            jobApplication.CreatedDate = DateTime.Now;

            await _jobApplicationRepository.AddAsync(jobApplication);
            var affectedRows = await _unitOfWork.CommitAsync();
            if (affectedRows <= 0)
                throw new Exception("Error Adding Job Application Request");
        }
    }
}
