using Microsoft.AspNetCore.Mvc;//kullanirken using
namespace dotnet_basics.Controllers;// tanimlarken namespace


public class HomeController :Controller
{

    public ActionResult About()//action metotu -string gonderdigin veri tipi
    {

       
        return View(); //View/Home/Index
    }

     public ActionResult Index() // home buraya yonlendirilir ilk acilista.http://localhost:5295/home/ bunu karsilar
    {

         int sayi1=10;

        int sayi2=20;
        
        ViewData["toplam"]=sayi1+sayi2;
        
        return View();
    }

   
     public ActionResult Contact()//View/Home/Contact
    {
        return View();
    }


}

