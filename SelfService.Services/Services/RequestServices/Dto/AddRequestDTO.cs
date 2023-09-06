using SelfService.Domain.DTO;
using SelfService.Entities.Enum;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using System;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class AddRequestDto
    {
        public AddRequestDto()
        {
            Employee = new EmployeeInfoDto();
            CreatedByEmployee = new EmployeeInfoDto()
            {
                UserProfileInfoAd = new Youxel.Dtos.ADUserInfo.UserProfileInfoADDto(),
                UserProfileInfoErp = new Youxel.Dtos.ERPUserInfo.UserProfileInfoERPDto()
                {
                    header = new Youxel.Dtos.ERPUserInfo.HeaderDto(),
                    data = new Youxel.Dtos.ERPUserInfo.DataDto()
                    {
                        genericProfile = new Youxel.Dtos.ERPUserInfo.GenericProfileDto()
                        {
                            jobInfo = new Youxel.Dtos.ERPUserInfo.JobInfoDto()
                            {
                                department = new Youxel.Dtos.ERPUserInfo.DepartmentDto(),
                                position = new Youxel.Dtos.ERPUserInfo.PositionDto()
                            }
                        }
                    }
                }
            };
        }
        public bool? OnBehalf { get; set; }
        public OnBehalfType? OnBehalfType { get; set; }
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ServiceId { get; set; }
        public string SubmittedRowDataJson { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        public int StatusId { get; set; } = 1;
        public Guid RequestPendingOnId { get; set; } = Guid.Parse("CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D");
        public EmployeeInfoDto Employee { get; set; }
        public EmployeeInfoDto CreatedByEmployee { get; set; }
        public string RequestOrder { get; set; } = " ";
        public bool IsReceived { get; set; } = false;
        public string ViewSubmittedForm { get; set; }
        public InitiateRequestDto[] Payload { get; set; }

    }
}
