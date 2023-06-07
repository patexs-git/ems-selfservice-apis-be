using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Domain.DTO.Service
{
 public  class LetterRequestObj
    {
        public LetterReciever letterReciever { get; set; }
        public string bankAccounts { get; set; }
        public string accountNumber { get; set; }
    }
}
