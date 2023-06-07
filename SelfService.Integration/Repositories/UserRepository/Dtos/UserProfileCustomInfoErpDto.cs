using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.UserRepository.Dtos
{
   public class UserProfileCustomInfoErpDto
    {
        [JsonProperty("header")] public Header header { get; set; }
        [JsonProperty("data")] public Data data { get; set; }
    }
    public class Status
    {
        public string code { get; set; }
        public string description { get; set; }
    }

    public class Header
    {
        public string requestID { get; set; }
        [JsonProperty("status")] public Status status { get; set; }
    }

    public class DateOfBirth
    {
        public string Hijri { get; set; }
        public string Gregorian { get; set; }
    }

    public class EmployeePersonalInfo
    {
        public string fullName { get; set; }
        public string email { get; set; }
        public string mobileNumber { get; set; }
        public int gender { get; set; }
        public string genderName { get; set; }
        public string maritalStatus { get; set; }
        public string nationalId { get; set; }
        public DateOfBirth dateOfBirth { get; set; }
    }

    public class Department
    {
        public string description { get; set; }
        public string name { get; set; }
        public string code { get; set; }
    }

    public class Region
    {
        public string jobDescription { get; set; }
        public string name { get; set; }
        public int code { get; set; }
    }

    public class EmployeeJobInformation
    {
        public string employeeType { get; set; }
        public string rankNumber { get; set; }
        public int degree { get; set; }
        public int jobNumber { get; set; }
        public string governmentServiceDate { get; set; }
        public string authorityJoiningDate { get; set; }
        public string employeeSupervisor { get; set; }
        public string jobTitle { get; set; }
        public Department department { get; set; }
        public Region region { get; set; }
    }

    public class GenericProfile
    {
        public EmployeePersonalInfo employeePersonalInfo { get; set; }
        public EmployeeJobInformation employeeJobInformation { get; set; }
    }

    public class Data
    {
        public GenericProfile genericProfile { get; set; }
    }



}
