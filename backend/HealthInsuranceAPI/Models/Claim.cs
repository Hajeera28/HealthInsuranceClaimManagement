using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthInsuranceAPI.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        [Required]
        public DateTime ClaimDate { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        public DateTime? SettlementDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ClaimAmount { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; }  

        public byte[]? DocumentPath { get; set; }

        public bool IsDeleted { get; set; } = false;

        public int CustomerPolicyId { get; set; }
        public CustomerPolicy CustomerPolicy { get; set; }

        public int ClaimOfficerId { get; set; }
        public ClaimOfficer ClaimOfficer { get; set; }


        public ICollection<ClaimHospital> ClaimHospitals { get; set; } = new List<ClaimHospital>();
    }
}

