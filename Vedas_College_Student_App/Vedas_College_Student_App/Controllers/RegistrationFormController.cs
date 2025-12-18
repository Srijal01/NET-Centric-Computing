using Microsoft.AspNetCore.Mvc;
using Vedas_College_Student_App.Models;

namespace Vedas_College_Student_App.Controllers
{
    public class RegistrationFormController : Controller
    {
        public IActionResult RegistrationFormView()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegistrationFormView(Vedas vedas)
        {
            return View(vedas);
        }


    }
}
