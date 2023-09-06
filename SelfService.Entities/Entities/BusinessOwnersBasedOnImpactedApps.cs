using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Entities.Entities
{
    public class BusinessOwnersBasedOnImpactedApps
    {
        public Guid Id { get; set; }
        public string ImpactedAppKey { get; set; }
        public string BusinessOwners { get; set; }
    }
}
