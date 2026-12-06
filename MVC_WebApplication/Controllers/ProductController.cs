using Microsoft.AspNetCore.Mvc;
using MVC_WebApplication.Models;
using System.Net.Mime;

namespace MVC_WebApplication.Controllers
{
    //[Route("Test")] while using route you must add new way on every action at this controller
    public class ProductController : Controller
    {
        //Add New Action

        //defautl >> Method baseUrl/controllerName/ActionName
        //            GET   BaseURL/ Product  /  jsonAction
        //Using attribute routing >> get/baseUrl/json

        [HttpGet("json")]
        public IActionResult JsonAction()
        {
            return Json("Hello From Json Action");
        }
        //default >> get baseUrl/product/GetProductByCode
        //Using attribute routing >> get/baseUrl/ProductCode/code

        [HttpGet("ProductCode/{code:int}")] //with constraints :int >> 404 if no match
        public IActionResult GetProductByCode(int code)
        {
            return Content("Hello from GetProductByCode");
        }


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
        //default >>GET baseUrl/product/searchProduct modelBinder(id=0) bind from route  "Lw mab3tesh haga"
        //default >>GET baseUrl/product/searchProduct/10 modelBinder(id=10) bind from route
        //default >>GET baseUrl/product/searchProduct?20 modelBinder(id=10) bind from query


        public IActionResult SearchProduct (int id)
        {
            return Json("Hello from searchProduct using mandatory int id ");
        }
        [HttpGet("complex")]
        public IActionResult ComplexSearch(ProductFilter filter) //Binder will create new ProductFilter obj & fill each property by it's name
        {
            return Json("Hello from ComplexSearch using Nullable term and minPrice");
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
