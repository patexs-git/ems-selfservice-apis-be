using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSTransferProcesRequestsDashboard : Entity
    {
        public int StatusId { get; set; }
        public string GradeEn { get; set; }
        public string GradeAr { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string SourcePortId { get; set; }//location
        public string SourcePortEn { get; set; }
        public string SourcePortAr { get; set; }
        public string DestinsionPortId { get; set; }
        public string DestinsionPortEn { get; set; }
        public string DestinsionPortAr { get; set; }
        public bool? FinanicalImpact { get; set; }
        public string JobTitle { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Guid? RequestId { get; set; } 
        public virtual RequestStatus Status { get; set; }
    }
}
