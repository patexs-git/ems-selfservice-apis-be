using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup
{
    public class ConsoleGroup
    {      
        public static readonly ConsoleGroup CPUOfficers = new ConsoleGroup("CPUOfficers", "Central Processing Unit (CPU)", "وحدة المعالجة المركزية");
        public static readonly ConsoleGroup CollectionOfficers = new ConsoleGroup("CollectionOfficers", "Collection", "التحصيل");
        public static readonly ConsoleGroup EntriesOfficers = new ConsoleGroup("EntriesOfficers", "Entries", "القيود");
        public static readonly ConsoleGroup RegistrationOfficers = new ConsoleGroup("RegistrationOfficers", "Registration", "التسجيل");
        public static readonly ConsoleGroup CPUL2Officers = new ConsoleGroup("CPUL2Officers", "Central Processing Unit Level-2 (CPU L2) Support", "وحدة المعالجة المركزية-2 (الدعم)");

        private ConsoleGroup(string code, string nameEn, string nameAr)
        {
            Code = code;
            NameEn = nameEn;
            NameAr = nameAr;
        }
        public string Code { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
    }
}
