using System.ComponentModel.DataAnnotations.Schema;

namespace Asp.netCoreCurdCansumAPI.Models
{
    public class UserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Image { get; set; }
        // Add other properties except IFormFile
        [NotMapped]
        public IFormFile Profile { get; set; }
    }

}
