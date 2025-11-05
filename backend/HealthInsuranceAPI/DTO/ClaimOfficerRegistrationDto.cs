using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.DTO
{
    public class ClaimOfficerRegistrationDto
    {
        [Required, StringLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }

        [Required, MaxLength(50)]
        public string Email { get; set; }

        [MaxLength(10)]
        public string PhoneNumber { get; set; }
    }
}