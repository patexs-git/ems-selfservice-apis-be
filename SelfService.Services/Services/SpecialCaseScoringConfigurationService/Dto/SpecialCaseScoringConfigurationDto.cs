using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto
{
    public class SpecialCaseScoringConfigurationDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string CaseCategoryNameEn { get; set; }
        public string CaseCategoryNameAr { get; set; }
        public int Score { get; set; }
        //public bool? IsDeleted { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string ModifiedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? CreatedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? ModifiedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string ModifiedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    }
}
