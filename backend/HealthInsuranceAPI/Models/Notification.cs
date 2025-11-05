using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? ClaimId { get; set; }
        public Claim? Claim { get; set; }
    }
}