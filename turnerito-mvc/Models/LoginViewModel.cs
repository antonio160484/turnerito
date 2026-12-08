using System.ComponentModel.DataAnnotations;

namespace turnerito_mvc.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingresá el nombre de usuario.")]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá la contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
