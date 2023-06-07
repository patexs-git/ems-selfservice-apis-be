using MediatR;
using Newtonsoft.Json;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using SelfService.Services.Services.EMS.Enum;
using SelfService.Services.Services.TasksService.Dto;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SelfService.Services.Services.EMS.DomainEvents.SapUpdatedInSpecialTransferRequest
{
    /// <summary>
    /// Update Compensation Data For Requester Based On The Date Entered By Compensation  
    /// </summary>
    public class UpdateCompensationWhenGovernorApproveCommand : IRequest
    {
        public Request Request { get; set; }
    }
    public class UpdateCompensationWhenGovernorApproveCommandHandler : IRequestHandler<UpdateCompensationWhenGovernorApproveCommand>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IEMSRepository _emsRepository;

        public UpdateCompensationWhenGovernorApproveCommandHandler(ITaskRepository taskRepository, IEMSRepository emsRepository)
        {
            _taskRepository = taskRepository;
            _emsRepository = emsRepository;
        }

        public async Task<Unit> Handle(UpdateCompensationWhenGovernorApproveCommand command, CancellationToken cancellationToken)
        {
            //Request Data
            var submittedReuestData = JsonConvert.DeserializeObject<InitiateRequestDto[]>(command.Request?.SubmittedRowDataJson);
            dynamic specialCircumstancesTransferRequest = JsonConvert.DeserializeObject<object>(submittedReuestData[1].value[0].ToString());

            //HR Data
            string hrBusinessPartnerLevel = '"' + "AdditionalDataEditableLevel" + '"' + ":" + '"' + SpecialTransferRequestRoleLevels.HRBusinessPartner + '"';
            var tasks = await _taskRepository.GetAllAsync(a => a.RequestId == command.Request.Id
                        && a.TaskSubmittedRowDataJson.Contains(SpecialTransferRequestAdditinalFromCodes.FillData)
                        && a.TaskSubmittedRowDataJson.Contains(hrBusinessPartnerLevel));
            if (!tasks.Any())
                throw new Exception("ERR_EMS_Internal_40");
            var hrTask = tasks.OrderBy(c => c.CompletionDate).LastOrDefault();
            var hrAdditinalDataForm = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(hrTask?.TaskSubmittedRowDataJson);
            var submittedHRAdditinalDataForm = hrAdditinalDataForm.Payload;

            //Compensation Data
            string compensationLevel = '"' + "AdditionalDataEditableLevel" + '"' + ":" + '"' + SpecialTransferRequestRoleLevels.Compensation + '"';
            tasks = await _taskRepository.GetAllAsync(a => a.RequestId == command.Request.Id
                       && a.TaskSubmittedRowDataJson.Contains(SpecialTransferRequestAdditinalFromCodes.FillData)
                       && a.TaskSubmittedRowDataJson.Contains(compensationLevel));
            if (!tasks.Any())
                throw new Exception("ERR_EMS_Internal_40");
            var compensationTask = tasks.OrderBy(c => c.CompletionDate).LastOrDefault();
            var compensationAdditinalDataForm = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(compensationTask?.TaskSubmittedRowDataJson);
            var submittedCompensationAdditinalDataForm = compensationAdditinalDataForm.Payload;

            var updateCompensationDto = new UpdateCompensationDto
            {
                BasicSalary = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_BasicSalary").value[0],
                TransportationAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_TransportationAllowance").value[0],
                HousingAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_HousingAllowance").value[0],
                k_9 = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_K").value[0],
                FieldPortAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_FieldPortAllowance").value[0],
                DistantLocationAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_RemoteLocationAllawance").value[0],
                TotalSalary = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_TotalSalary").value[0],
                //Grade = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "new_Grade").value[0].key,
                Grade = submittedHRAdditinalDataForm.FirstOrDefault(c => c.name == "grade").value.Any() ?
                    submittedHRAdditinalDataForm.FirstOrDefault(c => c.name == "grade").value[0] : null,
                EffectiveDate = submittedHRAdditinalDataForm.FirstOrDefault(c => c.name == "JoiningDate").value[0],
                RequestId = command.Request?.RequestOrder,
                EmployeeId = specialCircumstancesTransferRequest["id"],
            };

            var response = await _emsRepository.UpdateCompensation(updateCompensationDto);
            if (response == null)
                throw new Exception("ERR_EMS_Internal_40");

            return Unit.Value;
        }
    }
}
