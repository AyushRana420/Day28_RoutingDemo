using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Message"] = "Products Catalogue";
        return View();
    }

    public IActionResult Details(int id)
    {
        ViewData["ProductId"] = id;
        ViewData["Message"] = $"Product Details for ID: {id}";
        return View();
    }
}
