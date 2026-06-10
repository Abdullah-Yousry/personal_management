using System.ComponentModel.DataAnnotations;

namespace PersonalManegement
{
    public class UserRegisterDto
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Name is to long")]
        public string Name { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Password is to long")]
        [MinLength(8, ErrorMessage = "Password is to short")]
        public string Password { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }
}
