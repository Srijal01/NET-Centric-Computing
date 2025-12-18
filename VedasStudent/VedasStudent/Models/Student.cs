using System.ComponentModel.DataAnnotations;

namespace VedasStudent.Models
{
    public class Student
    {
        [Key]
        public int Roll { get; set; }
        [Required(ErrorMessage = "Name is Mandatory!")]
        public string stdName { get; set; } = "";
        [Required(ErrorMessage = "Address is Mandatory!")]
        public string stdAddress { get; set; } = "";
        [Required(ErrorMessage = "Semester is Mandatory!")]
        public string stdSemester { get; set; } = "";
        [Required(ErrorMessage = "College is Mandatory!")]
        public string stdCollege { get; set; } = "";
    }
}
