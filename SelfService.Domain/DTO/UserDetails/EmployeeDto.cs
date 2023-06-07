using System.Collections.Generic;

namespace SelfService.Domain.DTO.UserDetails
{
    public class EmployeeDto
    {


        public string firstName { get; set; }
        public string secondName { get; set; }
        public string thirdName { get; set; }
        public string lastName { get; set; }
        public string firstArabicName { get; set; }
        public string secondArabicName { get; set; }
        public string thirdArabicName { get; set; }
        public string lastArabicName { get; set; }
        public string employeeNumber { get; set; }
        public string fullName { get; set; }
        public string nationalIdentifier { get; set; }
        public string maritalStatusCode { get; set; }
        public string maritalStatus { get; set; }
        public string genderCode { get; set; }
        public string gender { get; set; }
        public string nationalityCode { get; set; }
        public string nationality { get; set; }
        public string birthDate { get; set; }
        public string birthTown { get; set; }
        public string religion { get; set; }
        public string emailAddress { get; set; }
        public string personType { get; set; }
        public string employeeCategory { get; set; }
        public string employeeCategoryId { get; set; }
        public string isEmployeeActive { get; set; }
        public string isEmployeeDiscountBarred { get; set; }
        public string personId { get; set; }
        public string disabilityCode { get; set; }

        public string disabilityCodeDescription { get; set; }

        public JobAssignmentDto jobAssignment { get; set; }
        public List<IdentificaitonDto> identificaiton { get; set; }
        public List<PhoneNumberDto> phoneNumber { get; set; }
        public List<AddressDto> address { get; set; }
        public string honorific { get; set; }

    }
}
