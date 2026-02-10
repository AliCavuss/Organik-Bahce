using Microsoft.AspNetCore.Mvc;

namespace Admin.Mvc.Controllers
{
    public class CategoryController : Controller
    {
        [HttpGet("category/create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet("category/{id:int}/edit")]
        public IActionResult Edit(int id)
        {
            ViewBag.Id = id;
            return View();
        }

        [HttpPost("category/{id:int}/delete")]
        public IActionResult Delete(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
