using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Repositories;
using FQ25L062_GitExoContact.WebApp.Models.Forms;
using Microsoft.AspNetCore.Mvc;

namespace FQ25L062_GitExoContact.WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthRepository _authRepository;

        public AuthController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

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
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            _authRepository.Execute(new RegisterCommand(form.Email, form.Passwd));

            ViewBag.Message = "Utilisateur enregistré";
            return View();
        }
    }
}
