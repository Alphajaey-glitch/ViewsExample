using Microsoft.AspNetCore.Mvc;

namespace ViewsExample.Controllers
{
    [Controller]
    public class ProductsController : Controller
    {
        [Route("/all-products")]
        public IActionResult All()
        {
            ViewBag.Title = "All Products";
            return View();
        }
    }
}
