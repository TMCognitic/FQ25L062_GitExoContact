using AspNetCoreGeneratedDocument;
using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Repositories;
using FQ25L062_GitExoContact.WebApp.Models.Forms;
using Microsoft.AspNetCore.Mvc;

namespace FQ25L062_GitExoContact.WebApp.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactRepository _contactRepository;
        private readonly ISession _session;

        public ContactController(IContactRepository contactRepository)
        {
            _session = HttpContext.Session;
            _contactRepository = contactRepository;
        }

        public IActionResult Index()
        {
            if (!_session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            return RedirectToAction("Create");
            //return View();
        }

        public IActionResult Create()
        {
            if (!_session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateContactForm form)
        {
            if (!_session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
                return View(form);

            _contactRepository.Execute(new CreateContactCommand(form.Nom, form.Prenom, form.Email, _session.GetInt32("UserId")!.Value));

            return RedirectToAction("Index");
        }
    }
}
