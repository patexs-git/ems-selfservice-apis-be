using System;
using System.Globalization;
using System.Text;

namespace SelfService.Services.Helpers.DateHelper
{
    public static class DateHelper
    {
        public static string ConvertToArabic(DateTime date)
        {
            TimeZoneInfo ast = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
            DateTime utc = date;
            DateTime ksa = TimeZoneInfo.ConvertTimeFromUtc(utc, ast);
            CultureInfo ci = new CultureInfo("ar-AE");
            DateTime dtt = Convert.ToDateTime(ksa);
            var arabicSaudiDate = ConvertToEasternArabicNumerals(dtt.ToString("dd-MMM-yy hh:mm", ci));
            return arabicSaudiDate;
        }

        public static string ConvertFromUtcToTimeZone(DateTime date)
        {
            TimeZoneInfo ast = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
            DateTime utc = date;
            DateTime ksa = TimeZoneInfo.ConvertTimeFromUtc(utc, ast);
            CultureInfo ci = new CultureInfo("ar-AE");
            DateTime dtt = Convert.ToDateTime(ksa);
            return dtt.ToString("g");
        }

        public static string ConvertToEasternArabicNumerals(string input)
        {
            var utf8Encoder = new UTF8Encoding();
            Decoder utf8Decoder = utf8Encoder.GetDecoder();
            StringBuilder convertedChars = new StringBuilder();
            char[] convertedChar = new char[1];
            byte[] bytes = new byte[] { 217, 160 };
            char[] inputCharArray = input.ToCharArray();
            foreach (char c in inputCharArray)
            {
                if (char.IsDigit(c))
                {
                    bytes[1] = Convert.ToByte(160 + char.GetNumericValue(c));
                    utf8Decoder.GetChars(bytes, 0, 2, convertedChar, 0);
                    convertedChars.Append(convertedChar[0]);
                }
                else
                {
                    convertedChars.Append(c);
                }
            }
            return convertedChars.ToString();
        }
    }
}
