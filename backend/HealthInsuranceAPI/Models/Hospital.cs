using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.Models
{
    public class Hospital
    {
        [Key]
        public int HospitalId { get; set; }

        [Required, StringLength(100)]
        public string HospitalName { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(20)]
        public string ContactNumber { get; set; }

        public byte[]? ImageUrl { get; set; }

        public bool IsDeleted { get; set; } = false;

        public int? UserId { get; set; }
        public User? User { get; set; }


        public ICollection<ClaimHospital> ClaimHospitals { get; set; } = new List<ClaimHospital>();
    }
}
