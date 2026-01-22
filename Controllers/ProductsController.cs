using Microsoft.AspNetCore.Mvc;

namespace SIXTEEN_CLOTHING.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
