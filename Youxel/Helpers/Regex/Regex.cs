using System;
using System.Text;

namespace Youxel.Helpers.Regex
{
    public static class Regex
    {
        public static string GetUserId(string email)
        {
            var userId = email.Substring(0, email.IndexOf("@"));
            return userId;
        }

        public static DateTime Truncate(this DateTime dateTime, TimeSpan timeSpan)
        {
            if (timeSpan == TimeSpan.Zero) return dateTime; // Or could throw an ArgumentException
            if (dateTime == DateTime.MinValue || dateTime == DateTime.MaxValue) return dateTime; // do not modify "guard" values
            return dateTime.AddTicks(-(dateTime.Ticks % timeSpan.Ticks));
        }

        public static bool CheckStringStartWithChar(string str)
        {
             var result = System.Text.RegularExpressions.Regex.IsMatch(str, @"^[a-zA-Z0-9-]+$");
            return result;
        }

        public static string ConvertGuidToOctetString(string objectGuid)
        {
            Guid guid = new Guid();
            if (Guid.TryParse(objectGuid, out var newGuid))
                guid = new Guid(objectGuid);
            byte[] byteGuid = guid.ToByteArray();
            string queryGuid = "";
            foreach (byte b in byteGuid)
            {
                queryGuid += @"\" + b.ToString("x2");
            }
            return queryGuid;
        }

        public static string EncodeEmail(string email)
        {
            var firstEncoding = PrepareEmailEncoding(email ?? "");

            var secondEncoding = PrepareEmailEncoding(firstEncoding);

            return secondEncoding;
        }

        private static string PrepareEmailEncoding(string s)
        {
            int startLength = 10;

            int lastLength = 5;

            var startString = GetRandomString(startLength);

            var lastString = GetRandomString(lastLength);

            var encodedEmail = string.Empty;

            var emailBytes = Encoding.ASCII.GetBytes(s);

            encodedEmail = Convert.ToBase64String(emailBytes);

            encodedEmail = $"{startString}{encodedEmail}{lastString}";
            return encodedEmail;
        }
        
        private static string GetRandomString(int length)
        {
            var charts = new char[length];

            var random = new Random();

            var characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            for (int i = 0; i < length; i++)
            {
                charts[i] = characters[random.Next(characters.Length)];
            }

            return new String(charts);
        }

        public static string DecodeEmail(string email)
        {
            var firstDecode = PrepareDecodedEmail(email);

            var secondDecode = PrepareDecodedEmail(firstDecode);

            return secondDecode;
        }

        private static string PrepareDecodedEmail(string email)
        {
            try
            {
                var length = email.Length - 15;

                var firstDecode = email.Substring(10, length);

                var decodedBytes = Convert.FromBase64String(firstDecode);

                var decodedString = Encoding.ASCII.GetString(decodedBytes);

                return decodedString;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
