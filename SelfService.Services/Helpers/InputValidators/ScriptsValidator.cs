using ServiceStack;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SelfService.Services.Helpers.InputValidators
{
    public class ScriptsValidator
    {
        protected ScriptsValidator() { }
        public static bool IsSecureInput(string input)
        {
            if (input == null || string.IsNullOrEmpty(input))
                return true;

            string pattern =@"[<>]";

            return !Regex.IsMatch(input, pattern);
        }
    }
}
