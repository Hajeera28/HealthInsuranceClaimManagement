using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required, MaxLength(50)]
        public string FullName { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(20)]
        public string PhoneNumber { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public byte[]? ImageUrl { get; set; }

        public bool IsDeleted { get; set; } = false;

        public int? UserId { get; set; }
        public User? User { get; set; }

        public ICollection<CustomerPolicy> CustomerPolicies { get; set; } = new List<CustomerPolicy>();
    }
}
