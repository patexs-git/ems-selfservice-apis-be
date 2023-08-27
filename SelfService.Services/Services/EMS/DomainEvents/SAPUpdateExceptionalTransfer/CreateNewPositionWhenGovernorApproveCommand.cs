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
using Youxel.Dtos;

namespace SelfService.Services.Services.EMS.DomainEvents.SAPUpdateExceptionalTransfer
{
    /// <summary>
    /// Create New Position When HR Choose No vacant
    /// Return PositionCode In Response
    /// </summary>
    public class CreateNewPositionWhenGovernorApproveCommand : IRequest<string>
    {
        public Request Request { get; set; }
    }
    public class CreateNewPositionWhenGovernorApproveCommandHandler : IRequestHandler<CreateNewPositionWhenGovernorApproveCommand, string>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IEMSRepository _emsRepository;
        private readonly Language _language;

        public CreateNewPositionWhenGovernorApproveCommandHandler(ITaskRepository taskRepository, IEMSRepository emsRepository)
        {
            _taskRepository = taskRepository;
            _emsRepository = emsRepository;
            _language = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? Language.En
                : Language.Ar;
        }

        public async Task<string> Handle(CreateNewPositionWhenGovernorApproveCommand command, CancellationToken cancellationToken)
        {
            try { 
            //Request Data
            var submittedReuestData = JsonConvert.DeserializeObject<InitiateRequestDto[]>(command.Request?.SubmittedRowDataJson);
            dynamic request = JsonConvert.DeserializeObject<object>(submittedReuestData[1].value[0].ToString());

            
            bool isVacant = request["transferType"].key == "withvacancy";
            if (isVacant)
            {
                string positionCode = request["jobCode"];
                return positionCode;
            }

            string managerId = request["futureManagerId"];
            var managerInfo = await _emsRepository.GetEmployeeInfoById(managerId);
            if (managerInfo == null) throw new Exception("ERR_EMS_Internal_38");
            string employeeId = request["employeeId"];
            var employeeInfo = await _emsRepository.GetEmployeeInfoById(employeeId);
            if (employeeInfo == null) throw new Exception("ERR_EMS_Internal_38");
            var employeePositionInfo = await _emsRepository.GetJobInfoByPositionId(employeeInfo.PositionId);
            if (employeePositionInfo == null) throw new Exception("ERR_EMS_Internal_38");
            var addPositionDto = new AddPositionDto()
            {
                JobCode = employeePositionInfo.JobCode,
                JobTitle = _language == Language.En ? employeePositionInfo.JobTitleEn : employeePositionInfo.JobTitleAr,
                LocationId = managerInfo.LocationId,
                SectorId = managerInfo.SectorId,
                GeneralDepartmentId = managerInfo.GeneralDepartmentId,
                DepartmentId = managerInfo.DepartmentId,
                ManagerId = managerId,
                EffectiveDate = request["expectedMovingDate"],
                Grade = employeeInfo.GradeEn,
                RequestId = command.Request.RequestOrder,
                EmployeeClass = managerInfo.CategoryEn,
                PositionCode = employeeInfo.PositionId
            };
            //get costCenterId
            string costCenterId = string.Empty; // agree with Mohammed Alshehri
            if (addPositionDto?.GeneralDepartmentId != null && addPositionDto.DepartmentId != null)
            {
                var departments = await _emsRepository.GetDepartmentsByGeneralDepartmenetId(addPositionDto.GeneralDepartmentId);
                var department = departments.FirstOrDefault(c => c.Id == addPositionDto.DepartmentId);
                costCenterId = department?.CostCenterId;
            }
            else if (addPositionDto?.SectorId != null && addPositionDto?.GeneralDepartmentId != null)
            {
                var generalDepartments = await _emsRepository.GetGeneralDepartmenetsBySectorId(addPositionDto.SectorId);
                var generalDepartment = generalDepartments.FirstOrDefault(c => c.Id == addPositionDto.GeneralDepartmentId);
                costCenterId = generalDepartment?.CostCenterId;
            }
            else if (addPositionDto?.SectorId != null)
            {
                var sectors = await _emsRepository.GetSectorsByLegalEntityId(null);
                var sector = sectors.FirstOrDefault(c => c.Id == addPositionDto.SectorId);
                costCenterId = sector?.CostCenterId;
            }

            addPositionDto.CostCenterId = costCenterId;
            var response = await _emsRepository.AddPosition(addPositionDto);
            if (response == null)
                throw new Exception("ERR_EMS_Internal_38");

            return response.Result?.positionCode;
            }
            catch (Exception e)
            {
                throw new Exception("ERR_EMS_Internal_40");
            }
        }
    }
}
