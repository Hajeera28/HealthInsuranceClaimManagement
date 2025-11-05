namespace HealthInsuranceAPI.DTO
{
    public class PolicyDto
    {
        //public int PolicyId { get; set; }
        public string? PolicyNumber { get; set; }
        public string? PolicyType { get; set; }
        public decimal PremiumAmount { get; set; }
        public decimal CoverageAmount { get; set; }
    }
}
