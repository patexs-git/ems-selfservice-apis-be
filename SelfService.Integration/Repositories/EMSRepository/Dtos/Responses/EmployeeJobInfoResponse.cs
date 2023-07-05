using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeJobInfoResponse
    {
        public EmployeeInfo EmployeeInfo { get;set; }
        public VacancyJobInfo VacancyJobInfo { get;set; }
        public EmployeeRatingDetailsResponse LatestEmployeeRating { get;set; }
        public EmployeeRatingDetailsResponse SecondLastRating { get;set; }
    }
}
