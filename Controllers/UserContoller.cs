using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers
{
    [Route("user/")]
    public class UserController : Controller
    {
        [HttpGet("Profile/{username}")]
        public IActionResult Profile(string username)
        {
            // Logic to retrieve user profile by username
            ViewData["Username"] = username;
            ViewData["Message"] = $"Profile page of user: {username}";
            return View();
        }
    }
}