using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.FormPrint
{
   public class NewAutomatingJobInterviewsForm
    {
        public string CandidateName { get; set; }
        public string IdIqamaNumber { get; set; }
        public string QualificationLevel { get; set; }
        public string Major { get; set; }
        public string GPA { get; set; }
        public string University { get; set; }
        public string CurrentEmployer { get; set; }
        public string YearsOfExperience { get; set; }
        public string NoticePeriod { get; set; }
        public string CurrentSalary { get; set; }
        public string ResumeSource { get; set; }
        public string Position { get; set; }
        public string Level { get; set; }
        public string Department { get; set; }
        public string Interview { get; set; }
        public string AcceptedForHiring { get; set; }
        public string RelativesInZATCADrobdown { get; set; }
        public string RelativesInZATCARemark { get; set; }
        //public string MemberEmail { get; set; }
        //public string MemberName { get; set; }
        //public string isChairman { get; set; } 
        public List<approvel>  Approvels { get; set; }
        //public string ChairmanType { get; set; }

    } 




    public class approvel {
     public string MemberEmail { get; set; }
    public string MemberName { get; set; }
    public string isChairman { get; set; }
    public string ChairmanType { get; set; }
}
}
