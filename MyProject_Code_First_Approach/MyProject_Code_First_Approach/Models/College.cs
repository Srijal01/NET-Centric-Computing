using System.ComponentModel.DataAnnotations;

namespace MyProject_Code_First_Approach.Models
{
    public class College
    {
        public int Id { get; set; }
        [Required]
        public string College_Name { get; set; } = "";
        [Required]
        public string College_Address { get; set; } = "";
        [Required]
        public string Colege_Phone { get; set; } = "";
        [Required]
        public string Colege_Courses { get; set; } = "";
    }
}
