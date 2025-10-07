using FQ25L062_GitExoContact.WebApp.Models.Forms;
using Microsoft.AspNetCore.Mvc;

namespace FQ25L062_GitExoContact.WebApp.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Register");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterForm form)
        {
            if (ModelState.IsValid)
            {
                return View(form);
            }

            ViewBag.Message = "Utilisateur enregistré";
            return View();
        }
    }
}
