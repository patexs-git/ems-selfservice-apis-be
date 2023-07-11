using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeRatingDetailsResponse
    {
        public string Rating { get; set; }
        public string Label { get; set; }
        public string EndDate { get; set; }
        public string StartDate { get; set; }
        public string LatestRating { get; set; }
    }
}
