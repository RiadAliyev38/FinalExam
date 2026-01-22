using System.ComponentModel.DataAnnotations;

namespace FinalExam.Areas.Admin.ViewModels.Members
{
    public class CreateMemberVM
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string FullName { get; set; }

        
        public IFormFile Image { get; set; }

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
