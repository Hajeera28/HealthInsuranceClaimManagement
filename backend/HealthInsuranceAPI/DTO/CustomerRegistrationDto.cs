using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.DTO
{
    public class CustomerRegistrationDto
    {
        [Required, StringLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(20)]
        public string PhoneNumber { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }
}