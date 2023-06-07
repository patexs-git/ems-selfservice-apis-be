using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TR_Training_Budget_History : Entity
    {
        public string EmployeeID { get; set; }
        public string UserID { get; set; }
        public string EmployeeName { get; set; }
        public string BusinessUnit { get; set; }
        public string Grade { get; set; }
        public string JobTitle { get; set; }
        public string Budget { get; set; }
        public string RemainingBudget { get; set; }
        public string ConsumeBudget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string Department { get; set; }
        public string Version { get; set; }
        public bool? IsActive { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
