using System.ComponentModel.DataAnnotations;

namespace PersonalManegement
{
    public class CategoryDto
    {
        [Required(ErrorMessage = "Name is required")] // Not null
        [MaxLength(100, ErrorMessage = "Name is too long")]
        public string Name { get; set; }
    }
}
