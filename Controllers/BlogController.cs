using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers
{
    [Route("blog/")]
    public class BlogController : Controller
    {
        [HttpGet("Archive")]
        public IActionResult Archive(int year, int month, int? day)
        {
            // Logic to retrieve blog posts by archive date
            ViewData["Year"] = year;
            ViewData["Month"] = month;
            ViewData["Day"] = day;
            ViewData["Message"] = $"Blog Archive for {year}-{month:D2}-{day:D2}";
            return View();
        }

    }
}