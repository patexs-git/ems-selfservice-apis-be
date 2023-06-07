using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.UserDetails
{
   public class Dependent
    {
        public string fullName { get; set; }
        public string firstName { get; set; }
        public string secondName { get; set; }
        public string thirdName { get; set; }
        public string lastName { get; set; }
        public string firstArabicName { get; set; }
        public string secondArabicName { get; set; }
        public string thirdArabicName { get; set; }
        public string lastArabicName { get; set; }
        public string relationTypeId { get; set; }
        public string relationTypeMeaning { get; set; }
        public string nationalIdentifier { get; set; }
        public object nationalityCode { get; set; }
        public object nationality { get; set; }
        public string gender { get; set; }
        public string genderCode { get; set; }
        public string birthDate { get; set; }
        public object email { get; set; }
        public string relationPersonId { get; set; }
    }
}
