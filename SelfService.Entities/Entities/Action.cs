using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Action : Entity /*, IAudited , IHasSoftDelete*/
    {
        public string Name { get; set; }
        public string LabelAr { get; set; }
        public string LabelEn { get; set; }
        public string ActionTakenLabelAr { get; set; }
        public string ActionTakenLabelEn { get; set; }
        public string StyleCode { get; set; }
        public string ButtonStyleCode { get; set; }
        public string ActionCode { get; set; }
        public bool? IsCommentRequired { get; set; }
        public bool? IsFormValidateBeforeExecuteActionRequired { get; set; }
        public bool IsAttachmentRequired { get; set; }
        public bool IsLocalAction { get; set; }
        public virtual ICollection<Task> Tasks { get; set; } = new Collection<Task>();
        public virtual ICollection<TaskAction> TaskActions { get; set; } = new Collection<TaskAction>();
        //public string ModifiedByName { get; set; }
        //public string CreatedByName { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public string CreatedById { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        //public string ModifiedById { get; set; }
        //public bool? IsDeleted { get; set; }
    }
}
