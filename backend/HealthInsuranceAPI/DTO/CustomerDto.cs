using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.DTO
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
       
        [StringLength(200)]
        public byte[] ImageUrl { get; set; }

    }
}
