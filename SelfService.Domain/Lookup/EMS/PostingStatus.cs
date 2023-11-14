using Microsoft.Extensions.FileSystemGlobbing;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup.EMS
{
    public class PostingStatus
    {
        public int Id { get; set; }
        public string PostingStatusEn { get; set; }
        public string PostingStatusAr { get; set; }
        public PostingStatus(int id, string postingStatusEn, string postingStatusAr)
        {
            Id = id;
            PostingStatusEn = postingStatusEn;
            PostingStatusAr = postingStatusAr;
        }
        public static readonly PostingStatus FirstTime = new PostingStatus(1, "FirstTime", "اول مرة");
        public static readonly PostingStatus Repeated = new PostingStatus(2, "Repeated", "متكررة");

        public static IEnumerable<PostingStatus> GetAll =>
        new[]
        {
               FirstTime, Repeated
        };
    }
}