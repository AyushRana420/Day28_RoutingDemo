using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers
{
    [Route("store")]
    public class StoreController : Controller
    {
        [HttpGet("")]
        [HttpGet("index")] //Defining routing with the help of attributes
        public IActionResult Index()
        {
            ViewData["Message"] = "Online store -  implemented via attribute routing";
            return View();
        }

        [HttpGet("category/{categoryName}")]
        public IActionResult ByCategory(string categoryName)
        {
            ViewData["CategoryName"] = categoryName;
            ViewData["Message"] = "Products in the selected category: " + categoryName;
            return View();
        }

        [HttpGet("product/{id:int}")]
        public IActionResult ProductDetails(int id)
        {
            ViewData["ProductId"] = id;
            ViewData["Message"] = "Details for product: " + id + " - Attributes Routing with Constraints";
            return View();
        }
    }
}