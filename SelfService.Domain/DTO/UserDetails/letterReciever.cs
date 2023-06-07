using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.UserDetails
{
   public class LetterReciever
    {
        public IEnumerable<CheckBoxOptions> letterReciever;
        public LetterReciever()
        {
            letterReciever = new List<CheckBoxOptions>();
        }
    }
}
