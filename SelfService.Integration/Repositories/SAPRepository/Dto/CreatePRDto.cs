using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.SAPRepository.Dto
{
    public class CreatePRDto
    {
        public string PRNumber { get; set; }
        public decimal totalValue { get; set; }
        public DateTime CreationDate { get; set; }
        public List<PrDetails> Details { get; set; }
        public List<Approval> ApprovalList { get; set; }
    } 
    public class Approval
    {
        public int Sequence { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } 
    }
   
    public class PrDetails
    {
        public string PrItemNumber { get; set; }
        public string ItemText { get; set; }
        public string ItemNumber { get; set; }
        public string CostCenter { get; set; }
        public decimal Quantity { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal ValuationPrice { get; set; }
        public DateTime DeliveryDate { get; set; }
    }
}

/*
 * # Header data:
- PR # num(10)
- PR total value Decimal(15)
- PR Creation date Date
 
# First item table: Approval List (array)
- Sequence (num(2))
- Employee (num(8))
- Employee Name ( string )
- Release action (char(1))
 
# Second table item data:
- PR item NUM(5)
- item text Char(40)
- item number char(18)
- cost center char(10)
- quantity Decimal(13)
- unit of measure Char(3)
- valuation price Decimal(11)
- Delivery date Date(8)

*/