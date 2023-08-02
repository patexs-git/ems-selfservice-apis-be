using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.DependentsIntegrationRepository.Dto
{
    public class GetDependentResponse
    {
        public GetDependentData getDependentData { get; set; }
        public object serviceOutput { get; set; }
    }

    public class Attachment
    {
        public string id { get; set; }
        public string name { get; set; }
        public string content { get; set; }
    }

    public class BirthInfo
    {
        public string countryCode { get; set; }
        public string date { get; set; }
    }

    public class Dependent
    {
        public Dependent2 dependent { get; set; }
        public BirthInfo birthInfo { get; set; }
        public PersonalInfo personalInfo { get; set; }
        public NationalId nationalId { get; set; }
        public string phoneNumber { get; set; }
    }

    public class Dependent2
    {
        public string relationship { get; set; }
        public string relatedPersonIdExternal { get; set; }
        public Attachment attachment { get; set; }
    }

    public class GetDependentData
    {
        public string employeeId { get; set; }
        public List<Dependent> dependents { get; set; }
    }

    public class Name
    {
        public string first { get; set; }
        public string middle { get; set; }
        public string third { get; set; }
        public string last { get; set; }
    }

    public class NationalId
    {
        public string cardType { get; set; }
        public string idNumber { get; set; }
        public Attachment attachment { get; set; }
    }

    public class PersonalInfo
    {
        public Name name { get; set; }
        public string relatedPersonIdExternal { get; set; }
        public string formalName { get; set; }
        public string nationalityCode { get; set; }
        public string gender { get; set; }
        public string salutation { get; set; }
        public string maritalStatus { get; set; }
        public string formalNameEnglish { get; set; }
        public Attachment attachment { get; set; }
    }
}
