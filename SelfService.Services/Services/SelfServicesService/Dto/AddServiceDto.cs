using System;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.Entities;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class AddServiceDto : IEntityDto<Guid?>
    {
       //[Required]
        [SwaggerSchema("Service Category ID")]
        public Guid? CategoryId { get; set; }

        [SwaggerSchema("Service Image ID For Web")]
        public string ImageUrl { get; set; }

        [SwaggerSchema("Service Active Image ID For Web")]
        public string ActiveImageUrl { get; set; }

        [SwaggerSchema("Service Active Image ID For Mobile")]
        public string ImageUrlPng { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Arabic Description can't be less than 1")]
        [MaxLength(5000, ErrorMessage = "Arabic Description can't be more than 5000")]
        [SwaggerSchema("Service Description Arabic")]
        public string DescriptionAr { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "English Description can't be less than 1")]
        [MaxLength(5000, ErrorMessage = "English Description can't be more than 5000")]
        [SwaggerSchema("Service Description English")]
        public string DescriptionEn { get; set; }

        public string NameAr { get; set; }

        public string NameEn { get; set; }

        [SwaggerSchema("Service Status")] public bool IsActive { get; set; }

        [Required]
        [SwaggerSchema("Service ID")]
        public Guid? Id { get; set; }

        [SwaggerSchema("Parent Service ID")]
        public Guid? ParentId { get; set; }

        [SwaggerSchema("update service to be parent service")]
        public bool HasSubService { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        
    }
}