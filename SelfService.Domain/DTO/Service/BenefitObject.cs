using System.Collections.Generic;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Domain.DTO.Service
{
    public class BenefitObject
    {
        public IEnumerable<CheckBoxOptions> SuggestionBenefits;
        public BenefitObject()
        {
            SuggestionBenefits = new List<CheckBoxOptions>();
        }
    }
}
