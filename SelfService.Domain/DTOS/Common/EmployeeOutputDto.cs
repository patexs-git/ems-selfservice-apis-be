using System;

namespace SelfService.Domain.DTOS.Common
{
    /// <summary>
    /// Employee Details
    /// </summary>
    public class EmployeeOutputDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; }
        public string MailNickname { get; set; }
    }
}