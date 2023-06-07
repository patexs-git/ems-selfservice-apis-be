using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TR_CourseTrainingBudget : Entity
    {
        [ForeignKey("TR_Course")]
        public Guid CourseId { get; set; }
        [ForeignKey("TR_Budget")]
        public Guid TrainingBudgetId { get; set; }
        public string RequestOrder { get; set; }
        public float TripEstimatedPrice { get; set; }
        public string UserId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual TR_Budget TrainingBudget { get; set; }
        public virtual TR_Course Course { get; set; }
    }
}
