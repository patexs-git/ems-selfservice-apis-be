using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.LOV
{
   public class ListGroupDto
    {
        public Guid Id { get; set; }

        public bool IsActive { get; set; }

        public Guid? ParentId { get; set; }

        public string CreatedByUserId { get; set; }

        public string ModifiedByUserId { get; set; }

        public DateTime? CreationDate { get; set; }

        public DateTime? ModificationDate { get; set; }

        public List<ValueDto> Values { get; set; }

        public List<Translation> Translations { get; set; }

        public int ValuesCount { get; set; }
    }
}
