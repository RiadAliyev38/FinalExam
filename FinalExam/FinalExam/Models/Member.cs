using FinalExam.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace FinalExam.Models
{
    public class Member:BaseEntity
    {
        [Required]
        [MaxLength(50,ErrorMessage ="Cox uzundur")]
        [MinLength(3,ErrorMessage ="Qisadir")]
        public string FullName { get; set; }
        [Required]
        public string Image { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string Position { get; set; }
        [Required]
        [MaxLength(500, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string Description { get; set; }
    }
}
