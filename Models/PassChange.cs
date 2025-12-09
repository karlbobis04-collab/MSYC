#nullable disable
using System.ComponentModel.DataAnnotations;

namespace MYSC.Models
{
    public class PassChange
    {
        [Required]
        public string OldPassword { get; set; }

        [Required]
        public string NewPassword { get; set; }
        [Required]
        public string ConfirmPassword { get; set;}
    }
}
