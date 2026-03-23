using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementSystem.Controllers
{
    public class Teacher : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
