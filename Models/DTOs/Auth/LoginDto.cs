using System.ComponentModel.DataAnnotations;

namespace CS_PROJ_TEST_NEW.Models.DTOs.Auth
{
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
