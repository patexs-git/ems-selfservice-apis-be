using SelfService.Domain.DTO.BpmDto.Request.RequestDtos;
using System;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.FormRepository.Dtos.FormView
{
     

    public class EducationAllowanceDto
    {
        public string RequestOrder { get; set; }
        public DateTime RequestDate { get; set; }
        public int DependentNumber { get; set; }
        public dynamic AcademicYear { get; set; }
        public dynamic AcademicTerm { get; set; }
        public dynamic AcademicTermKey { get; set; }
        public string TotalAmount { get; set; }
        public List<DependentNameDto> DependentNames { get; set; }


    }
    public class SubmittedRowDataJsonDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<SubmittedRowDataJsonValueDto> Value { get; set; }
        public string Type { get; set; }

        public string label { get; set; }
        public string multipleValue { get; set; }
        public string SubmitUser { get; set; } 
    }
    public class SubmittedRowDataJsonValueDto
    {
        public dynamic EmployeeName { get; set; }
        public DDLDto AcademicYear { get; set; }
        public DDLDto AcademicTerm { get; set; }
        public dynamic UserId { get; set; } 
        public dynamic nationalId { get; set; } 
        public dynamic DependentAge { get; set; } 
        public dynamic DependentAge2 { get; set; } 
        public dynamic DependentAg3 { get; set; }
        public int Amount { get; set; }  
        public int? Amount2 { get; set; }   
        public int? Amount3 { get; set; }  
        public DependentNameDto DependentName { get; set; } 
        public DependentNameDto DependentName2 { get; set; } 
        public DependentNameDto DependentName3 { get; set; } 
        public AttachmentsDto attachments { get; set; } 
    }
    public class DDLDto
    {
        public dynamic Key { get; set; }
        public dynamic Text { get; set; }  
    }
    public class DependentNameDto
    {
        public dynamic Key { get; set; }
        public dynamic Text { get; set; } 
        public dynamic NationalId { get; set; } 
        public dynamic ReceiptsIssueDate { get; set; } 
        public dynamic DependentAge { get; set; } 
        public dynamic DependentBirthDate { get; set; } 
        public dynamic Amount { get; set; } 
    }
    public class AttachmentsDto
    {
        public dynamic Name { get; set; }
        public List<object> Value { get; set; }
        public dynamic Type { get; set; }
    }



    public class ValueDto
    {
        public dynamic Name { get; set; }
        public List<int> Value { get; set; }
        public dynamic Type { get; set; }
    }

    public class SubmittedAdditonalDataJsonDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<ValueDto> Value { get; set; }
        public string Type { get; set; }

        public string label { get; set; }
        public string multipleValue { get; set; }
        public string SubmitUser { get; set; }
    }
    public class SubmittedAdditonalDataJsonValueDto
    { 
        public int Amount { get; set; }
        public int? Amount2 { get; set; }
        public int? Amount3 { get; set; } 
        public int? ApprovedAmount1 { get; set; }
        public int? ApprovedAmount2 { get; set; }
        public int? ApprovedAmount3 { get; set; } 
    }
}
