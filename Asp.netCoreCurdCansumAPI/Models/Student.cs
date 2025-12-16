using System.ComponentModel.DataAnnotations;

namespace Asp.netCoreCurdCansumAPI.Models
{
    public class Student
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Gander { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public int Standard { get; set; }
        [Required]
        public string FatherName { get; set; }
    }
    

}
