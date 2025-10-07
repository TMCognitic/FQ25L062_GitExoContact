using System.ComponentModel.DataAnnotations;

namespace FQ25L062_GitExoContact.WebApp.Models.Forms
{
#nullable disable
    public class CreateContactForm
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Nom { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Prenom { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Email { get; set; }
    }
}
