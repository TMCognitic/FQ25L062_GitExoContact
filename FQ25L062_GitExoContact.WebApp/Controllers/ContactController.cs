using BStorm.Tools.CommandQuerySeparation.Results;
using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Queries;
using FQ25L062_GitExoContact.Domain.Repositories;
using FQ25L062_GitExoContact.WebApp.Models.Forms;
using Microsoft.AspNetCore.Mvc;

namespace FQ25L062_GitExoContact.WebApp.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactRepository _contactRepository;

        public ContactController(IContactRepository contactRepository)
        {            
            _contactRepository = contactRepository;
        }

        public IActionResult Index()
        {
            if (!HttpContext.Session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            ICqsResult<IEnumerable<Contact>> queryResult = _contactRepository.Execute(new ContactsQuery(HttpContext.Session.GetInt32("UserId")!.Value));

            return View(queryResult.Content);
        }

        public IActionResult Create()
        {
            if (!HttpContext.Session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateContactForm form)
        {
            if (!HttpContext.Session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
                return View(form);

            _contactRepository.Execute(new CreateContactCommand(form.Nom, form.Prenom, form.Email, HttpContext.Session.GetInt32("UserId")!.Value));

            return RedirectToAction("Index");
        }
                
        public IActionResult Delete(int id)
        {
            if (!HttpContext.Session.Keys.Contains("UserId"))
                return RedirectToAction("Login", "Auth");

            _contactRepository.Execute(new DeleteContactCommand(id, HttpContext.Session.GetInt32("UserId")!.Value));
            return RedirectToAction("Index");
        }
    }
}
