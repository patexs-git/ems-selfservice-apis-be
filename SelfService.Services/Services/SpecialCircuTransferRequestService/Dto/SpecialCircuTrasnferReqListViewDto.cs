using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService.Dto
{
    public class SpecialCircuTrasnferReqListViewDto
    {
        public Guid Id { get; set; }
        //public string JobTitleId { get; set; }
        public string JobTitleNameAr { get; set; }
        public string JobTitleNameEn { get; set; }

        //public string SectorId { get; set; }
        public string SectorNameAr { get; set; }
        public string SectorNameEn { get; set; }

        //public string GeneralDepId { get; set; }
        public string GeneralDepNameAr { get; set; }
        public string GeneralDepNameEn { get; set; }

        //public string DepartmentId { get; set; }
        public string DepartmentNameAr { get; set; }
        public string DepartmentNameEn { get; set; }

        //public string DivisionId { get; set; }
        public string DivisionNameAr { get; set; }
        public string DivisionNameEn { get; set; }

        //public string FocalPointId { get; set; }
        public string FocalPointNameAr { get; set; }
        public string FocalPointNameEn { get; set; }

    }
}
