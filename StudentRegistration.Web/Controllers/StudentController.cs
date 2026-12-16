using Microsoft.AspNetCore.Mvc;

namespace StudentRegistration.Web.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
    }
}
