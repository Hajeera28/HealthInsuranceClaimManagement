using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.Models
{
    public class ClaimOfficer
    {
        [Key]
        public int ClaimOfficerId { get; set; }

        [Required, StringLength(100)]
        public string OfficerName { get; set; }

        [Required, MaxLength(50)]
        public string Email { get; set; }

        [MaxLength(10)]
        public string PhoneNumber { get; set; }

        [StringLength(50)]
        public string Department { get; set; }

        public bool IsDeleted { get; set; } = false;

        public int? UserId { get; set; }
        public User? User { get; set; }

        // One-to-many
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}
