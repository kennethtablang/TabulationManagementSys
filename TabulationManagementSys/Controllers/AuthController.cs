using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
