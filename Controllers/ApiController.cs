using System.Runtime.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers
{
    [Route("api/")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        [HttpGet("products")]
        public IActionResult GetProducts()
        {
            // Simulate fetching data from a database
            var products = new[]
            {
                new { Id = 1, Name = "Product 1", Price = 10.0 },
                new { Id = 2, Name = "Product 2", Price = 20.0 },
                new { Id = 3, Name = "Product 3", Price = 30.0 }
            };
            return Ok(products);
        }

        [HttpGet("products/{id:int}")]
        public IActionResult GetProduct(int id)
        {
            // Simulate fetching a product by ID
            var product = new { Id = id, Name = $"Product {id}", Price = id * 10.0 };
            return Ok(product);
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            var status = new { Status = "API is running", Timestamp = DateTime.UtcNow };
            return Ok(status);
        }

        [HttpGet("version")]
        public IActionResult GetVersion()
        {
            var version = new { Version = "1.0.0", Description = "API Version 1.0", FrameworkName = ".NET 6" };
            return Ok(version);
        }

        //Adding an action for version route
        [HttpGet("v{version:regex(^[[0-9]]+\\.[[0-9]]+$)}/info")]
        public IActionResult Version(string version)
        {
            var apiVersion = new { Version = version, SupportedFeatures = new[] { "Feature1", "Feature2", "Feature3" } };
            return Ok(apiVersion);
        }
    }
}