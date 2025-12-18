using System.ComponentModel.DataAnnotations;

namespace Vedas_College_Student_App.Models
{
    public class Vedas
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Username is Mandadory"), MaxLength(15)]
        public string Username { get; set; } = "";
        [Required(ErrorMessage = "Password is Mandadory")]
        public string Password { get; set; } = "";
    }
}
