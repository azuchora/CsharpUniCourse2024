using System.ComponentModel.DataAnnotations;

namespace testowy.Dtos.User
{
    public class RegisterUserDto
    {
        [Required]
        public required string Username { get; set; }
        
        [Required]
        [EmailAddress]
        public required string Email {  get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
