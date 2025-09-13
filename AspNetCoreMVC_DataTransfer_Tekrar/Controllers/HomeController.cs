using AspNetCoreMVC_DataTransfer_Tekrar.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreMVC_DataTransfer_Tekrar.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var values = Data.Values;

            var categories = Data.Categories;

            
            return View(values);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Value value)
        {
            return View();
        }
    }
}
