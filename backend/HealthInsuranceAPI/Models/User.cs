using System.ComponentModel.DataAnnotations;

namespace HealthInsuranceAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }  
        [Required, StringLength(50)]
        public string Role { get; set; } 

        public bool IsDeleted { get; set; } = false;
    }
}
