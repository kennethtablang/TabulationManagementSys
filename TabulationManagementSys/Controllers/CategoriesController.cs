using Microsoft.AspNetCore.Mvc;

namespace TabulationManagementSys.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
