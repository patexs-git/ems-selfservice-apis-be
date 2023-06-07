using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class RequestCommentAttachment : Entity/*, IAudited*/
    {
        public Guid RequestCommentId { get; set; }
        public Guid FileId { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
        public bool IsPublic { get; set; }
        //public string AttachmentDisplaySize { get; set; }
        //public string UploadedByJobTitleAr { get; set; }
        //public string UploadedByJobTitleEn { get; set; }
        //public string UploadedByPersonId { get; set; }
        //public string UploadedByEmail { get; set; }
        //public string UploadedByNameEn { get; set; }
        //public string UploadedByNameAr { get; set; }
        //public string UploadedByDepartmentNameEn { get; set; }
        //public string UploadedByDepartmentNameAr { get; set; }
        //public string UploadedByEmpId { get; set; }
        //public string UploadedByEmployeeNumber { get; set; }
        //public string AttachmentType { get; set; }
        //public string UserId { get; set; }
        public virtual RequestComment RequestComment { get; set; }
        //public string ModifiedByName { get; set; }
        //public string CreatedByName { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public string CreatedById { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        //public string ModifiedById { get; set; }
    }
}
