using System.ComponentModel.DataAnnotations;

namespace ModelBindingMinimalAPI.Models.Dto
{
    public class ProductDto
    {
        [Required]
        public string Name { get; set; }

        [Range(1, 9999)]
        public decimal Price { get; set; }
    }
}
