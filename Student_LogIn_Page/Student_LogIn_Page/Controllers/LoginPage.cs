using Microsoft.AspNetCore.Mvc;

namespace Student_LogIn_Page.Controllers
{
    public class LoginPage : Controller
    {
        public IActionResult LoginPageView()
        {
            return View();
        }
    }
}
