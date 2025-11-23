using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class ContestsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
