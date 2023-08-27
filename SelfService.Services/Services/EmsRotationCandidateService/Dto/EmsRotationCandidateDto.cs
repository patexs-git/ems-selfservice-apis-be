using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.EmsRotationCandidateService.Dto
{
    public class EmsRotationCandidateDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string EmployeeId { get; set; }
        public string CompensationUser { get; set; }
        public string HRBPUser { get; set; }
        //public int SectorId { get; set; }
        //public int GeneralDepartmentId { get; set; }
        //public int DepartmentId { get; set; }
        //public int DevisionId { get; set; }
        public string PositionCode { get; set; }
    }
}
