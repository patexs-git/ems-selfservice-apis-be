using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class OnboardingChecklistConfiguration : Entity//, IAudited, IHasSoftDelete
    {
        public string TaskNameEn { get; set; }
        public string TaskNameAr { get; set; }
        public DateTime? CreatedDate { get; set; }
        //public string ModifiedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? CreatedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? ModifiedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string ModifiedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public bool? IsDeleted { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
