using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class ContestantsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
