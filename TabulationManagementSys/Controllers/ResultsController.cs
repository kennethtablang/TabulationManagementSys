using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class ResultsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
