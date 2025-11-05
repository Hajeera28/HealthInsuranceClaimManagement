using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.Models
{
    public class CustomerPolicy
    {
        [Key]
        public int CustomerPolicyId { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int PolicyId { get; set; }
        public Policy Policy { get; set; }

        public DateTime PurchaseDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}