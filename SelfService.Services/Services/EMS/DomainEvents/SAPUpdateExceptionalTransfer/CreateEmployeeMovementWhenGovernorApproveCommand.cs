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

namespace SelfService.Services.Services.EMS.DomainEvents.SAPUpdateExceptionalTransfer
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
            try
            {
                //Request Data
                var submittedReuestData = JsonConvert.DeserializeObject<InitiateRequestDto[]>(command.Request?.SubmittedRowDataJson);
                dynamic request = JsonConvert.DeserializeObject<object>(submittedReuestData[1].value[0].ToString());


                bool isVacant = request["transferType"].key == "withVacancy";
                if (!isVacant)
                    return Unit.Value;
                string employeeId = request["employeeId"];
                var employeeInfo = await _emsRepository.GetEmployeeInfoById(employeeId);
                if (employeeInfo == null) throw new Exception("ERR_EMS_Internal_38");
                
                var addEmployeeMovementDto = new AddEmployeeMovementDto
                {
                    RequestId = command.Request?.RequestOrder,
                    EmployeeId = request["employeeId"],
                    JoiningDate = employeeInfo.HiringDate,
                    EffectiveDate = request["expectedMovingDate"],
                    PositionId = command.PositionCode,
                };

                var response = await _emsRepository.AddEmployeeMovement(addEmployeeMovementDto);
                if (response == null)
                    throw new Exception("ERR_EMS_Internal_41");

                return Unit.Value;
            }
            catch (Exception e)
            {
                throw new Exception("ERR_EMS_Internal_40");
            }
        }
    }
}
