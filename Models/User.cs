using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ecomerce.Enums;


namespace Ecomerce.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        [Required]
        [MaxLength(100, ErrorMessage = "Adress should not be greter then 100 character")]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public UserRoleEnum UserRole { get; set; } = UserRoleEnum.User;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}