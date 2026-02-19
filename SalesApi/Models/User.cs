using System.ComponentModel.DataAnnotations;

namespace SalesApi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        public byte[] Password { get; set; } = null!;  // hashed password

        [Required]
        public byte[] Salt { get; set; } = null!;      // random salt

        public bool IsActive { get; set; } = true;
    }
}
