using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FinalExam.ViewModels.Accounts
{
    public class LoginVm
    {
        [Required]
        [MaxLength(100, ErrorMessage = "Cox uzundur")]
        [MinLength(3, ErrorMessage = "Qisadir")]
        public string NameOrEmail { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        public bool IsPersisted { get; set; }

    }
}
