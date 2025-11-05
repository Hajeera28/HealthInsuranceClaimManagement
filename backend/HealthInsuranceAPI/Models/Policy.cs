using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthInsuranceAPI.Models
{
    public class Policy
    {
        [Key]
        public int PolicyId { get; set; }

        [Required, StringLength(50)]
        public string? PolicyNumber { get; set; }

        [Required, StringLength(50)]
        public string? PolicyType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PremiumAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CoverageAmount { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<CustomerPolicy> CustomerPolicies { get; set; } = new List<CustomerPolicy>();
        public ICollection<Claim>? Claims { get; set; }
    }
}
