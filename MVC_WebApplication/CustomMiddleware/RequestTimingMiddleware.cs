using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace MVC_WebApplication.CustomMiddleware
{
    public class RequestTimingMiddleware
    {
        //context means request , next : is the next middleware

        //MiddlewareClass Requirement
        //1)constructor with RequestDelegate Parameter
        //2)public invake Method  return task , accept httpContext first
        private readonly RequestDelegate _next;
        
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync (HttpContext context)
        {
            var watch = Stopwatch.StartNew(); //request
            Console.WriteLine("Request Started");

            await _next.Invoke(context);

            watch.Stop();

            Console.WriteLine($"{context.Request.Path}: {watch.ElapsedMilliseconds} ms");

        }
    }
}
