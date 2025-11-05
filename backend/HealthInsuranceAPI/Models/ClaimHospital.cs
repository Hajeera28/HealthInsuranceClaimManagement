namespace HealthInsuranceAPI.Models
{
    public class ClaimHospital
    {
        public int ClaimId { get; set; }
        public Claim Claim { get; set; }

        public int HospitalId { get; set; }
        public Hospital Hospital { get; set; }
    }
}
