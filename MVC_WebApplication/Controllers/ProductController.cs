using Microsoft.AspNetCore.Mvc;

namespace MVC_WebApplication.Controllers
{
    public class ProductController:Controller
    {
        public string Index()
        {
            return "Hello From Index";
        }
    }
}
