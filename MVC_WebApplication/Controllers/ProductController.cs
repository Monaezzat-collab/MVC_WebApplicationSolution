using Microsoft.AspNetCore.Mvc;
using MVC_WebApplication.Models;

namespace MVC_WebApplication.Controllers
{
    public class ProductController : Controller
    {
        public ContentResult Index()
        {
            ContentResult result = new ContentResult()
            {
                Content = "<h1>Hello from product index </h1>",
                StatusCode = 200,
                ContentType = "text/HTML"

            }; return result;


        }
        [HttpGet]
        public JsonResult GetAllProducts()
        {
            var product = new List<Product>()
            {
            new() {Id=10,Name="Iphone"},
            new() { Id=20,Name="Laptop"},
            
            };
            return Json(product);
        }

        public IActionResult GetProductById(int id)
        {
            if (id<0)
            {
                return BadRequest();
            }else if (id==0)
            {
                return RedirectToAction(nameof(Index));
            }
            else if (id<10)
            {
                return NotFound();
            }
            else
            {
                return Json(new Product()
                {
                    Id = id,
                    Name = "Laptop"
                });
            }

            
        }
        public IActionResult RedirectToLink()
        {
            return Redirect("https://learn.microsoft.com/en-us/dotnet/");
        }
        //public IActionResult FileAction()
        //{
        //    var fileBytes = System.IO.File.ReadAllBytes("wwwroot/files/Spanish b1.jpg");
        //    return File(fileBytes,"application/image","Certificate");
        //}
        
    }
    
    
}
