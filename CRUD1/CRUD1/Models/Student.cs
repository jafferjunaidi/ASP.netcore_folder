using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD1.Models
{
    public class Student
    {
        [Key]
        public int Id{ get; set; }

        [Required(ErrorMessage ="Required*")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Required*")]
        public string Father_name { get; set; }

        [Required(ErrorMessage = "Required*")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Required*")]
        [Display(Name ="Department")]
        public int Department_Id{ get; set; }

        [Required(ErrorMessage = "Required*")]
        public string Mobile_number { get; set; }

        [Required(ErrorMessage = "Required*")]
        public string Description { get; set; }

        [NotMapped]
        public string Department { get; set; }
    }
}
