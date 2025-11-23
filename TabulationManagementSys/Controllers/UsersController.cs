using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
