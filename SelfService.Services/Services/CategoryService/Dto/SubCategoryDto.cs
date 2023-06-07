using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SelfService.Services.Services.SelfServicesService.Dto;

namespace SelfService.Services.Services.CategoryService.Dto
{
    public class SubCategoryDto
    {
        public Guid? Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string ParentCategoryName { get; set; }
        public string ImageUrl { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public ICollection<ServiceDto> Services = new Collection<ServiceDto>();
    }
}
