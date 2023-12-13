using SelfService.Domain.Enum.EMS;
using System;
using System.Collections.Generic;

namespace SelfService.Domain.DTO.RotationPlanPreparation
{
    public class RotationPlanPreparationDto
    {
        public PlanType PlanType { get; set; }
        public RotationPeriodType RotationPeriod { get; set; }
        public int? NumOfEmployees { get; set; }
        public PlanPreparationDDLDto Sector { get; set; }
        public EmployeesToBeRotatedType EmployeesToBeRotated { get; set; }
        public RetationPlanAuto RotationPlanAutoDetails { get; set; }
        public UploadAttachmentResponse RotationPlanFileUpload { get; set; }
    }

    public class RetationPlanAuto
    {
        public EmployeesToBeRotatedSpecification EmployeesToBeRotatedSpecification { get; set; }
        public List<PlanPreparationDDLDto> Locations { get; set; }
        public List<PlanPreparationDDLDto> jobTitles { get; set; }
        public Grade Grade { get; set; }
    }
    public class Grade
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }

    public class UploadAttachmentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsPublic { get; set; }
        public string FileSize { get; set; }
        public string DocumentType { get; set; }
    }
}
