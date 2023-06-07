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
    /// Create Employee Movement Based On PositionCode 
    /// </summary>
    public class CreateEmployeeMovementWhenGovernorApproveCommand : IRequest
    {
        public Request Request { get; set; }
        public string PositionCode { get; set; }
    }
    public class CreateEmployeeMovementWhenGovernorApproveCommandHandler : IRequestHandler<CreateEmployeeMovementWhenGovernorApproveCommand>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IEMSRepository _emsRepository;

        public CreateEmployeeMovementWhenGovernorApproveCommandHandler(ITaskRepository taskRepository, IEMSRepository emsRepository)
        {
            _taskRepository = taskRepository;
            _emsRepository = emsRepository;
        }

        public async Task<Unit> Handle(CreateEmployeeMovementWhenGovernorApproveCommand command, CancellationToken cancellationToken)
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
                throw new Exception("ERR_EMS_Internal_41");
            var hrTask = tasks.OrderBy(c => c.CompletionDate).LastOrDefault();
            var hrAdditinalDataForm = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(hrTask?.TaskSubmittedRowDataJson);
            var submittedHRAdditinalDataForm = hrAdditinalDataForm.Payload;

            var vacantFiled = submittedHRAdditinalDataForm.FirstOrDefault(c => c.name == "new_Vacant");
            string vacantValue = vacantFiled.value[0].key;
            bool isVacant = vacantValue.ToLower() == "vacant";
            if (!isVacant)
                return Unit.Value;

            string hiringDate = specialCircumstancesTransferRequest["hiringDate"];
            var addEmployeeMovementDto = new AddEmployeeMovementDto
            {
                RequestId = command.Request?.RequestOrder,
                EmployeeId = specialCircumstancesTransferRequest["id"],
                JoiningDate = hiringDate.Substring(0, 10),
                EffectiveDate = submittedHRAdditinalDataForm.FirstOrDefault(c => c.name == "JoiningDate").value[0],
                PositionId = command.PositionCode,
            };

            var response = await _emsRepository.AddEmployeeMovement(addEmployeeMovementDto);
            if (response == null)
                throw new Exception("ERR_EMS_Internal_41");

            return Unit.Value;
        }
    }
}
