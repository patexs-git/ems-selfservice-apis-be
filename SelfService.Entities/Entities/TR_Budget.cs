using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TR_Budget : Entity
    {
        public string EmployeeID { get; set; }
        public string UserID { get; set; }
        public string EmployeeName { get; set; }
        public string BusinessUnit { get; set; }
        public string Grade { get; set; }
        public string JobTitle { get; set; }
        public float Budget { get; set; }
        public float RemainingBudget { get; set; }
        public float ConsumeBudget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string Department { get; set; }
        public string Version { get; set; }
        public bool IsActive { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public virtual ICollection<TR_CourseTrainingBudget> CourseTrainingBudgets { get; set; } = new Collection<TR_CourseTrainingBudget>();
    }
}
