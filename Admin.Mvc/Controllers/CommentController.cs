using Microsoft.AspNetCore.Mvc;

namespace Admin.Mvc.Controllers
{
    public class CommentController : Controller
    {
        [HttpGet("comments")]
        public IActionResult List()
        {
            return View();
        }

        [HttpPost("comment/{id:int}/approve")]
        public IActionResult Approve()
        {
            return View();
        }
    }
}
