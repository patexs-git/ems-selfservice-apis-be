using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService.Dto
{
    public class SpecialCircuTrasnferReqLevelLookupsIdsDto
    {
        public Guid Id { get; set; }
        public string JobTitleId { get; set; }
        public string SectorId { get; set; }
        public string GeneralDepId { get; set; }
        public string DepartmentId { get; set; }
        public string DivisionId { get; set; }
        public string FocalPointId { get; set; }
    }
}
