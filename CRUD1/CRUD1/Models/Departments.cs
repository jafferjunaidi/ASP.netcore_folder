using System.ComponentModel.DataAnnotations;

namespace CRUD1.Models
{
    public class Departments
    {
        [Key]
        public int Id{ get; set; }

        public string Department{ get; set; }

    }
}
