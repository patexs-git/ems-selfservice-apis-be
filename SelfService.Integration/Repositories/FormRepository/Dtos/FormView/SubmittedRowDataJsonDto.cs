using System;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.FormRepository.Dtos.FormView
{
     

    public class EducationAllowanceDto
    {
        public string RequestOrder { get; set; }
        public DateTime RequestDate { get; set; }
        public int DependentNumber { get; set; }
        public string AcademicYear { get; set; }
        public string AcademicTerm { get; set; }
        public long TotalAmount { get; set; }
        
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
        public string EmployeeName { get; set; }
        public DDLDto AcademicYear { get; set; }
        public DDLDto AcademicTerm { get; set; }
        public string UserId { get; set; } 
        public string nationalId { get; set; } 
        public string DependentAge { get; set; } 
        public string DependentAge2 { get; set; } 
        public string DependentAg3 { get; set; }
        public long Amount { get; set; } = 0;
        public long Amount2 { get; set; } = 0;
        public long Amount3 { get; set; } = 0;
        public DependentNameDto DependentName { get; set; } 
        public DependentNameDto DependentName2 { get; set; } 
        public DependentNameDto DependentName3 { get; set; } 
        public AttachmentsDto attachments { get; set; } 
    }
    public class DDLDto
    {
        public string Key { get; set; }
        public string Text { get; set; }  
    }
    public class DependentNameDto
    {
        public string Key { get; set; }
        public string Text { get; set; } 
        public string NationalId { get; set; } 
        public string ReceiptsIssueDate { get; set; } 
        public string DependentAge { get; set; } 
        public string DependentBirthDate { get; set; } 
        public string Amount { get; set; } 
    }
    public class AttachmentsDto
    {
        public string Name { get; set; }
        public List<object> Value { get; set; }
        public string Type { get; set; }
    }
}
