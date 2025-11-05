using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.DTO
{
    public class SignUpDto
    {

        [Required, StringLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }
        [Required, StringLength(50)]
        public string Role { get; set; }
    }
}
