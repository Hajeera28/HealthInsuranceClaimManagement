using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.DTO
{
    public class HospitalRegistrationDto
    {
        [Required, StringLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(20)]
        public string ContactNumber { get; set; }
    }
}