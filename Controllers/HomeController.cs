using Microsoft.AspNetCore.Mvc;

namespace ViewsExample.Controllers
{
    [Controller]
    public class HomeController : Controller
    {
        [Route("/home")]
        [Route("/")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
