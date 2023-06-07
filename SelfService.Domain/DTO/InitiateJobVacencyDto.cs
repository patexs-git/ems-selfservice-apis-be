using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO
{
  public  class InitiateJobVacencyDto
    {
      
       
        public List<InitiateJobVacencyRequestDto> Payload { get; set; }
        public string CreatedForUsername { get; set; }
        public bool? OnBehalf { get; set; }

        public string FormCode { get; set; }

        public int FormVersion { get; set; }



    }



    public class InitiateJobVacencyRequestDto
    {
        //Use in Case Resubmit request 
        public string RequestId { get; set; }
        public InitiateRequestDto[] Payload { get; set; }
        public string JobCode { get; set; }

    }



}
