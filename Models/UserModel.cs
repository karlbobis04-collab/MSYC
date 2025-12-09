using System.ComponentModel.DataAnnotations;
#nullable disable
namespace MYSC.Models
{
    public class UserModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
