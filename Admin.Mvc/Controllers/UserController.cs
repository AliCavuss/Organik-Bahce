using Microsoft.AspNetCore.Mvc;

namespace Admin.Mvc.Controllers
{
    public class UserController : Controller
    {
        [HttpGet("users")]
        public IActionResult List()
        {
            return View();
        }

        [HttpPost("user/{id:int}/approve")]
        public IActionResult Approve()
        {
            return View();
        }
    }
}
