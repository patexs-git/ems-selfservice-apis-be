using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest
{
    public class User
    {
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        [JsonProperty("personType")]
        public string PersonType { get; set; }
        [JsonProperty("employeeCategory")]
        public string EmployeeCategory { get; set; }
        [JsonProperty("employeeCategoryId")]
        public string EmployeeCategoryId { get; set; }
        [JsonProperty("isEmployeeActive")]
        public string IsEmployeeActive { get; set; }
        [JsonProperty("isEmployeeDiscountBarred")]
        public string IsEmployeeDiscountBarred { get; set; }
        [JsonProperty("personId")]
        public string PersonId { get; set; }
        [JsonProperty("religion")]
        public string Religion { get; set; }
        [JsonProperty("disabilityCode")]
        public string DisabilityCode { get; set; }

        [JsonProperty("honorific")]
        public string Honorific { get; set; }
        [JsonProperty("headOfDepartmentId")]
        public string HeadOfDepartmentId { get; set; }
        [JsonProperty("hijriBirthDate")]
        public string HijriBirthDate { get; set; }
        [JsonProperty("disabilityCodeDescription")]
        public string DisabilityCodeDescription { get; set; }
        public bool IsErpUser { get; set; }
        [JsonProperty("birthTown")]
        public string BirthTown { get; set; }
        [JsonProperty("nationality")]
        public string Nationality { get; set; }
        [JsonProperty("firstName")]
        public string FirstName { get; set; }
        [JsonProperty("secondName")]
        public string SecondName { get; set; }
        [JsonProperty("thirdName")]
        public string ThirdName { get; set; }
        [JsonProperty("lastName")]
        public string LastName { get; set; }
        [JsonProperty("firstArabicName")]
        public string FirstArabicName { get; set; }
        [JsonProperty("secondArabicName")]
        public string SecondArabicName { get; set; }
        [JsonProperty("thirdArabicName")]
        public string ThirdArabicName { get; set; }
        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }
        [JsonProperty("lastArabicName")]
        public string LastArabicName { get; set; }
        [JsonProperty("fullName")]
        public string FullName { get; set; }
        [JsonProperty("nationalIdentifier")]
        public string NationalIdentifier { get; set; }
        [JsonProperty("maritalStatusCode")]
        public string MaritalStatusCode { get; set; }
        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }
        [JsonProperty("genderCode")]
        public string GenderCode { get; set; }
        [JsonProperty("gender")]
        public string Gender { get; set; }
        [JsonProperty("nationalityCode")]
        public string NationalityCode { get; set; }
        [JsonProperty("employeeNumber")]
        public string EmployeeNumber { get; set; }
        public bool IsActive { get; set; }
    }
}
