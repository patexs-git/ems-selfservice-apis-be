using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.Entities;

namespace SelfService.Services.Services.CategoryService.Dto
{
    public class AddCategoryDto : IEntityDto<Guid?>
    {
        [SwaggerSchema("Category ID Is Required for update")]
        public Guid? Id { get; set; }
        [SwaggerSchema("Parent Category ID")]
        public Guid? ParentId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "English Name can't be less than 1")]
        [MaxLength(30, ErrorMessage = "English Name can't be more than 30")]
        [SwaggerSchema("Category Name English")]
        public string NameEn { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Arabic Name can't be less than 1")]
        [MaxLength(30, ErrorMessage = "Arabic Name can't be more than 30")]
        [SwaggerSchema("Category Name Arabic")]
        public string NameAr { get; set; }

        [ServiceStack.DataAnnotations.Required]

        //[Required]
        // will be handle from FE team
        [SwaggerSchema("Category Image ID")]
        public string ImageUrl { get; set; }

        [SwaggerSchema("List of Sub Categories")]
        public List<CategoryDto> SubCategories { get; set; } = new List<CategoryDto>();
        
    }
}
