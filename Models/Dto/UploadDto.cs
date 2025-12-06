using System.ComponentModel.DataAnnotations;

namespace ModelBindingMinimalAPI.Models.Dto
{
    public class UploadDto
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
