using AspNetCoreGeneratedDocument;
using dotnet_basics.Models;
using Microsoft.AspNetCore.Mvc;
namespace dotnet_basics.Controllers;

public class ProductsController : Controller
{


List<Products> products = new() 
{
    new Products { Id = 1, Title = "iPhone 15",      Image = "samsung-s23.png",      Price = 50000, IsActive = true,  IsHome = true  },
    new Products { Id = 2, Title = "Samsung S24",    Image = "samsung-s25.png",           Price = 42000, IsActive = true,  IsHome = false },
    new Products { Id = 3, Title = "Xiaomi 13",      Image = "samsung-s25.png",      Price = 31000, IsActive = true,  IsHome = true  },
    new Products { Id = 4, Title = "OnePlus 12",     Image = "samsung-s23.png",     Price = 37000, IsActive = false, IsHome = false },
    new Products { Id = 5, Title = "Google Pixel 8", Image = "samsung-s25.png",        Price = 45000, IsActive = true,  IsHome = true  },
    new Products { Id = 6, Title = "Huawei P60",     Image = "samsung-s25.png",    Price = 39000, IsActive = false, IsHome = false }
};


    public ActionResult Index()
    {
        return View(products);
    }


    public ActionResult Details(int id)


    {

      Products? product=products.Where(a=>a.Id==id).FirstOrDefault();



        return View(product);
    }




    public ActionResult List()
    {

   
    

        return View(products);





    }

    public ActionResult Update()
    {
        return View();

    }



}
