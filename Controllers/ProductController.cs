using Microsoft.AspNetCore.Mvc;
using What_Is_MVC.Models;

namespace What_Is_MVC.Controllers
{
    public class ProductController : Controller
    {
        public ActionResult Index()
        {
            // Act as a controller and return a view with a list of products
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Description = "A high-performance laptop", Category = "Electronics", Price = 999.99 },
                new Product { Id = 2, Name = "Smartphone", Description = "A latest model smartphone", Category = "Electronics", Price = 799.99 },
                new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones", Category = "Audio", Price = 199.99 }
            };

            //Return the list of products to the view
            return View(products);
        }
    }
}
