using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Ecomerce.DTOs.Auth
{
    public class UserRegisterDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        [Required]
        [MaxLength(100, ErrorMessage = "Adress should not be greter then 100 character")]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}