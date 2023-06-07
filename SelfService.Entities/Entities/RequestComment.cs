using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class RequestComment : Entity , IAudited , IHasSoftDelete
    {
        public Guid RequestId { get; set; }
        public string Comment { get; set; }
        public string CommentedByJobTitleAr { get; set; }
        public string CommentedByJobTitleEn { get; set; }
        public string CommentedByPersonId { get; set; }
        public string CommentedByEmail { get; set; }
        public string CommentedByNameEn { get; set; }
        public string CommentedByNameAr { get; set; }
        public string CommentedByDepartmentNameEn { get; set; }
        public string CommentedByDepartmentNameAr { get; set; }
        public string CommentedByEmpId { get; set; }
        public string CommentedByEmployeeNumber { get; set; }
        public string CommentedByEmployeeDomain { get; set; }
        //public string UserId { get; set; }
        public Guid? MessageId { get; set; }
        public virtual Request Request { get; set; }
        public virtual ICollection<RequestCommentAttachment> Attachments { get; set; } = new Collection<RequestCommentAttachment>();
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public bool? IsDeleted { get; set; }
        public bool IsPrivate { get; set; }
    }
}
