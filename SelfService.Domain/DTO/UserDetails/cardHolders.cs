using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.UserDetails
{
  public  class cardHolders
    {
      public IEnumerable<DropDownOptions> Dependents; 

      public cardHolders()
      {
          Dependents = new List<DropDownOptions>();
      }
  }
}
