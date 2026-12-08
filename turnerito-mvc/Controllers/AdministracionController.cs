using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using turnerito_mvc.Models;

namespace turnerito_mvc.Controllers
{
    [Route("administracion")]
    public class AdministracionController : Controller
    {
        private readonly SignInManager<Profesional> _signInManager;

        public AdministracionController(SignInManager<Profesional> signInManager)
        {
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        [HttpGet("acceso")]
        public IActionResult Acceso(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Turno");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost("acceso")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Acceso(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Usuario,
                model.Contrasena,
                isPersistent: false,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return LocalRedirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Turno");
            }

            ModelState.AddModelError(string.Empty, "El usuario o la contraseña son incorrectos.");
            return View(model);
        }

        [Authorize]
        [HttpPost("salir")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Salir()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
