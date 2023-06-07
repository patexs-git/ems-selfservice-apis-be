using System;

namespace SelfService.Integration.Repositories.FileRepository.Dtos
{
    public class FileTokenDto
    {
        public Guid FileId { get; set; }
        public string Token { get; set; }
    }
}
