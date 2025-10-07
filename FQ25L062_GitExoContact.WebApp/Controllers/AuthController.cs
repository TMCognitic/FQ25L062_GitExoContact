using BStorm.Tools.CommandQuerySeparation.Results;
using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Queries;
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
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginForm form)
        {
            if(!ModelState.IsValid)
                return View(form);

            ICqsResult<User> queryResult = _authRepository.Execute(new LoginQuery(form.Email, form.Passwd));
            if (queryResult.IsFailure)
            {
                ViewBag.ErrorMessage = queryResult.ErrorMessage;
                return View(form);
            }

            HttpContext.Session.SetInt32("UserId", queryResult.Content!.Id);

            return RedirectToAction("Index", "Contact");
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
