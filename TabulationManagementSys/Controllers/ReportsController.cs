using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
