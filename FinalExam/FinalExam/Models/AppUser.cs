using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FinalExam.Models
{
    public class AppUser:IdentityUser
    {
        [Required]
        [MaxLength(50,ErrorMessage ="Cox uzundur")]
        [MinLength(3,ErrorMessage ="Qisadir")]
        public string Name { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string Surname { get; set; }
    }
}
