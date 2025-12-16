using System.ComponentModel.DataAnnotations;

namespace Asp.netCoreCurdCansumAPI.Models
{
    public class Account
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
