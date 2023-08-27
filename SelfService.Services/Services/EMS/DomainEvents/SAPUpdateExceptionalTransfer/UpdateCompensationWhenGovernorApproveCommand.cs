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
            try
            {
                //Request Data
                var submittedReuestData = JsonConvert.DeserializeObject<InitiateRequestDto[]>(command.Request?.SubmittedRowDataJson);
                dynamic request = JsonConvert.DeserializeObject<object>(submittedReuestData[1].value[0].ToString());

                //Compensation Data
                string compensationLevel = '"' + "AdditionalDataEditableLevel" + '"' + ":" + '"' + '5' + '"';
                var tasks = await _taskRepository.GetAllAsync(a => a.RequestId == command.Request.Id
                           && a.TaskSubmittedRowDataJson.Contains(compensationLevel));
                if (!tasks.Any())
                    throw new Exception("ERR_EMS_Internal_40");
                var compensationTask = tasks.OrderBy(c => c.CompletionDate).LastOrDefault();
                var compensationAdditinalDataForm = JsonConvert.DeserializeObject<AddtionalFormDataFromTaskDto>(compensationTask?.TaskSubmittedRowDataJson);
                var submittedCompensationAdditinalDataForm = compensationAdditinalDataForm.Payload;
                string employeeId = request["employeeId"];
                var employeeInfo = await _emsRepository.GetEmployeeInfoById(employeeId);
                if (employeeInfo == null) throw new Exception("ERR_EMS_Internal_38");
                var updateCompensationDto = new UpdateCompensationDto
                {
                    BasicSalary = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureBasicSalary").value.Count()>0? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureBasicSalary").value[0]: submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldBasicSalary").value[0],
                    TransportationAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureTransportationAllowance").value.Count()>0? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureTransportationAllowance").value[0]: submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldTransportationAllowance").value[0],
                    HousingAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureHousingAllowance").value.Count()>0? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureHousingAllowance").value[0]: submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldHousingAllowance").value[0],
                    k_9 = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureK9").value.Count()>0? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureK9").value[0]: submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldK9").value[0],
                    FieldPortAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureFieldPortAllowance").value.Count() > 0 ? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureFieldPortAllowance").value[0] : submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldFieldPortAllowance").value[0],
                    DistantLocationAllowance = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureDistantLocationAllowance").value.Count() > 0 ? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureDistantLocationAllowance").value[0] : submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldDistantLocationAllowance").value[0],
                    TotalSalary = submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureTotalSalary").value.Count() > 0 ? submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "futureTotalSalary").value[0] : submittedCompensationAdditinalDataForm.FirstOrDefault(c => c.name == "oldTotalSalary").value[0],
                    Grade = employeeInfo.GradeEn,
                    EffectiveDate = request["expectedMovingDate"],
                    RequestId = command.Request?.RequestOrder,
                    EmployeeId = request["employeeId"],
                };

                var response = await _emsRepository.UpdateCompensation(updateCompensationDto);
                if (response == null)
                    throw new Exception("ERR_EMS_Internal_40");

                return Unit.Value;
            }
            catch(Exception e)
            {
                throw new Exception("ERR_EMS_Internal_40");
            }
        }
    }
}
