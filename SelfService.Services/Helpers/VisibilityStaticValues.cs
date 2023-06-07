using System.Linq;
using Microsoft.Extensions.Configuration;

namespace SelfService.Services.Helpers
{
    public class VisibilityStaticValues
    {
        private readonly IConfiguration _configuration;
        public VisibilityStaticValues(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public static string VisibilityDefaultValue = "all"; 
        public static string VisibilityBlackListDefaultValue = "none"; 
        public static string VisibilityWhiteListDefaultValue = "non";
        public string[] VisibilityErpValues
        {
            get { return new[] {VisibilityDefaultValue, "yes", "no"}; }
        }
        public string[] VisibilityGenderValues
        {
            get { return new[] { VisibilityDefaultValue, "male", "female" }; }
        } 
        public string[] VisibilityGradeValues
        {
            get { return new[] { VisibilityDefaultValue, "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13" }; }
        } 
        public string[] VisibilityNationalityValues
        {
            get { return new[] { VisibilityDefaultValue, "saudi", "nonsaudi" }; }
        } 
        public string[] VisibilityDomainValues
        {
            get
            {
                var domains = _configuration["DomainName"].Split(',').Select(t=>t.ToLower()).Concat(new []{VisibilityDefaultValue}).ToArray();

                return domains;
            }
        } 
        
    }
}