using System.ComponentModel.DataAnnotations;

namespace FQ25L062_GitExoContact.WebApp.Models.Forms
{
#nullable disable
    public class RegisterForm
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8)]
        public string Passwd { get; set; }
    }
}
