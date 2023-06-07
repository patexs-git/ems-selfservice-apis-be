using System.Collections.Generic;

namespace SelfService.Domain.Lookup.EMS
{
    public class RelativeRelationship
    {
        public static readonly RelativeRelationship Father = new RelativeRelationship("father", "Father", "الوالد");
        public static readonly RelativeRelationship Mother = new RelativeRelationship("mother", "Mother", "الوالده");
        public static readonly RelativeRelationship Brother = new RelativeRelationship("brother", "Brother", "الأخ");
        public static readonly RelativeRelationship Sister = new RelativeRelationship("sister", "Sister", "الأخت");
        public static readonly RelativeRelationship Uncle = new RelativeRelationship("uncle", "Uncle", "العم أو الخال");
        public static readonly RelativeRelationship Cousin = new RelativeRelationship("cousin", "Cousin", "إبن العم أو الخال");

        private RelativeRelationship(string id, string nameEn, string nameAr)
        {
            Id = id;
            NameEn = nameEn;
            NameAr = nameAr;
        }

        public static IEnumerable<RelativeRelationship> GetAll =>
         new[]
         {
               Father,Mother, Brother, Sister,Uncle,Cousin
         };

        public string Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
    }
}
