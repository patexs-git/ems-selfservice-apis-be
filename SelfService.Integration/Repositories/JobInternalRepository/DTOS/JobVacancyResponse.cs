using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.JobInternalRepository.DTOS
{
    public class JobVacancyResponse
    {
        public string Title { get; set; }
        public DateTime Dateofposting { get; set; }
        public int Yearsofexperience { get; set; }
        public string Education { get; set; }

        public string Vacancy { get; set; }
        public DateTime Dateofrelease { get; set; }
        public int Jobcode { get; set; }
        public DateTime StartDate { get; set; }
        public string Company { get; set; }
        public string Competency { get; set; }
        public string Jobfamily { get; set; }
        public int Status { get; set; }
        public string Incumbent { get; set; }
        public string Employeeclass { get; set; }
        public int Type { get; set; }
        public int Grade { get; set; }
        public string FTE { get; set; }

        public bool ToBeRecruited { get; set; }

        public string Level1 { get; set; }
        public string Level1Type { get; set; }

        public string Level2 { get; set; }
        public string Level2Type { get; set; }
        public string Level3 { get; set; }
        public string Level3Type { get; set; }
        public string Level4 { get; set; }
        public string Level4Type { get; set; }

        public string Level5 { get; set; }
        public string Level5Type { get; set; }

        public string Location { get; set; }
        public string Costcentre { get; set; }

        public bool MultipleIncumbentAllowed { get; set; }
        public bool BudgetedPosition { get; set; }
        public string PositionCriticality { get; set; }

        public int StandardWeeklyHours { get; set; }

        public int CriticalityScore { get; set; }
        public string JobRequisition { get; set; }
        public string Comment { get; set; }

        public string Notes { get; set; }
        public string Level6 { get; set; }
        public string Hirelevelposition { get; set; }
        public int Minsalary { get; set; }
        public int Maxsalary { get; set; }
    }
}
