using Microsoft.AspNetCore.Mvc;
using MVC_WebApplication.CustomMiddleware;

namespace MVC_WebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //==============SERVICES==================
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();
            //============END OF SERVICES=============

            //============START OF PIPELINES==========


            //===================CUSTOM MIDDLEWARES
            app.UseMiddleware<RequestTimingMiddleware>();

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Hello"); //works on request
            //    await next.Invoke(context); //invoke returns task

            //    Console.WriteLine("Bye");//works on response

            //});

            
            // Configure the HTTP request pipeline.
            //Catch unhandling exception at staging/Production environment
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                // reminder to send https if you send http
                app.UseHsts();
            }




            //redirect from http>>https
            app.UseHttpsRedirection();
            //which controller/Action you want (to handle your request)
            //All Actions/Controller found here
            //At first to define "you 'll pass next middleware or not"
            app.UseRouting();

            app.UseAuthentication(); //Who're You?(Cookie/GWT) will pass to next middleware anyways
            app.UseAuthorization(); //are you allowed?


            //serve static files from "wwwroot" public .net 9+ before >> useStaticFiles();line before UseRouting();
            app.MapStaticAssets();
            //our URLPatterns & we can repeat it 1+ at least one must be found
            //Custom Routes at first (before general one)

            //app.MapControllerRoute(
            //    name:"default",
            //    pattern:"{controller}/{action}")//variable segment 
            //    .WithStaticAssets();
            ////will show 404 it's just baseURL without default values 


            //customized action rout (baseURL: shop/11)
            app.MapControllerRoute(
                name:"shop",
                pattern: "shop/{id}",
                defaults: new
                {
                    Controller="Product",
                    Action="getProductById"
                    
                }
                );

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();


            //============END OF PIPELINES=============

            //===THE START OF YOUR APP (TO BE ABLE TO RECIEVE REQUESTS)===
            app.Run();
        }
    }
}
