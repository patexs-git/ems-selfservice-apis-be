using System;
using System.Collections.Generic;
using System.Linq;

namespace SelfService.Domain.Lookup.EMS
{
    public class WeekDay
    {
        public static readonly WeekDay Sunday = new WeekDay(DayOfWeek.Sunday, "Sunday", "الأحد");
        public static readonly WeekDay Monday = new WeekDay(DayOfWeek.Monday, "Monday", "الإثنين");
        public static readonly WeekDay Tuesday = new WeekDay(DayOfWeek.Tuesday, "Tuesday", "الثلاثاء");
        public static readonly WeekDay Wednesday = new WeekDay(DayOfWeek.Wednesday, "Wednesday", "الأربعاء");
        public static readonly WeekDay Thursday = new WeekDay(DayOfWeek.Thursday, "Thursday", "الخميس");
        public static readonly WeekDay Friday = new WeekDay(DayOfWeek.Friday, "Friday", "الجمعة");
        public static readonly WeekDay Saturday = new WeekDay(DayOfWeek.Saturday, "Saturday", "السبت");

        private WeekDay(DayOfWeek dayOfWeek, string nameEn, string nameAr)
        {
            DayOfWeek = dayOfWeek;
            NameEn = nameEn;
            NameAr = nameAr;
        }

        public DayOfWeek DayOfWeek { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }

        public static IEnumerable<WeekDay> GetAll =>
          new[]
          {
              Sunday,Monday,Tuesday,Wednesday,Thursday,Friday,Saturday
          };

        public static WeekDay GetByDayOfWeek(DayOfWeek dayOfWeek) => GetAll.First(c => c.DayOfWeek == dayOfWeek);
    }
}
