using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthInsuranceAPI.DTO
{
    public class ClaimDto
    {
        [Required]
        public DateTime ClaimDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ClaimAmount { get; set; }

        [Required]
        public int CustomerPolicyId { get; set; }
    }
}
