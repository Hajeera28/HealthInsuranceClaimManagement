namespace HealthInsuranceAPI.DTO
{
    public class HospitalDto
    {
      
        public string HospitalName { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public byte[] ImageUrl { get; set; }

        public List<int> HospitalIds { get; set; }

    }
}
