using System.ComponentModel.DataAnnotations;

namespace FinalExam.ViewModels.Accounts
{
    public class RegisterVm
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string Name { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string Surname { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
