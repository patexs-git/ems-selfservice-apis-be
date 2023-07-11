using Newtonsoft.Json;
using System;

namespace SelfService.Services.Helpers.InputValidators
{
    public class UserData
    {
        public string userId { get; set; }
        public string employeeName { get; set; }
        public string department { get; set; }
        public string JobTitle { get; set; }
    }
    public class UserDataValidator
    {
        public UserDataValidator() { }
        public UserDataValidator(string data)
        {
            Parse(data);
        }
        private UserData userData;
        public bool IsValid(string data)
        {
            userData = Parse(data);
            return IsValid();
        }
        public bool IsValid()
        {
            return CheckAllPropertiesNotNullOrWhiteSpace(userData);
        }

        public UserData Parse(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                    throw new ArgumentNullException("User info can't be null");
                userData = JsonConvert.DeserializeObject<UserData>(data);
                if (userData == null)
                {
                    throw new ArgumentNullException("User info can't be null");
                }
            }
            catch
            {
                throw;
            }

            return userData;
        }

        public static bool CheckAllPropertiesNotNullOrWhiteSpace(UserData obj)
        {
            Type type = obj.GetType();
            var properties = type.GetProperties();

            foreach (var property in properties)
            {
                string value = property.GetValue(obj)?.ToString();
                if (string.IsNullOrWhiteSpace(value))
                {
                    return false;
                }
            }

            return true;
        }

    }
}
