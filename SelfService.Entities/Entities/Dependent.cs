using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Dependent : Entity
    {
        public string RelatedPersonIdExternal { get; set; }
        public string needMedicalInsurance { get; set; }
        public string activationDate { get; set; }
        public string NationalIdAttachment { get; set; }
        public string FamilyCardAttachment { get; set; }
        public string ParentsFamilyCardAttachment { get; set; }
    }
}
