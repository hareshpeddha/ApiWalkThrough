using System.ComponentModel.DataAnnotations;

namespace SalesApi.Models
{
    public class RegisterRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }    // optional if you use username only
        [Required]
        public string Password { get; set; }
    }
}
