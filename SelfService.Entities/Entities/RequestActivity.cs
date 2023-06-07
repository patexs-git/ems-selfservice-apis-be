using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
  public  class RequestActivity : Entity /*, IAudited*/
    {
        public Guid RequestActivityTypeId { get; set; }
        public DateTime CreationDate { get; set; }
        public string ActivityUserJobTitleAr { get; set; }
        public string ActivityUserJobTitleEn { get; set; }
        public string ActivityUserPersonId { get; set; }
        public string ActivityUserEmail { get; set; }
        public string ActivityUserNameEn { get; set; }
        public string ActivityUserNameAr { get; set; }
        public string ActivityUserDepartmentNameEn { get; set; }
        public string ActivityUserDepartmentNameAr { get; set; }
        public string ActivityUserEmpId { get; set; }
        public string ActivityEmployeeNumber { get; set; }
        public Guid RequestId { get; set; }
        public string ActivityTextAr { get; set; }
        public string ActivityTextEn { get; set; }
        //public string UserId { get; set; }

        public virtual Request Request { get; set; }
        public virtual RequestActivityType RequestActivityType { get; set; }
        //public string ModifiedByName { get; set; }
        //public string CreatedByName { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public string CreatedById { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        //public string ModifiedById { get; set; }
    }
}
